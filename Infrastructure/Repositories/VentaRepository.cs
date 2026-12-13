using Microsoft.EntityFrameworkCore;
using Npgsql;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.DTOs.Ventas;
using TiendaVasquez.Domain.Mappers;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class VentaRepository(ApplicationDbContext db, ILogger<VentaRepository> logger) : IVentaRepository
{
    public Task<DescuentoProductoDto?> ObtenerConfiguracionAsync(Guid productoId, CancellationToken ct) =>
        db.Productos.Where(x => x.Id == productoId)
            .Select(x => new DescuentoProductoDto(x.Id, x.Nombre, new(x.UmbralDescuento, x.MontoDescuento)))
            .SingleOrDefaultAsync(ct);

    public async Task<bool> GuardarConfiguracionAsync(Guid productoId, ConfiguracionDescuentoDto configuracion, CancellationToken ct) =>
        await db.Productos.Where(x => x.Id == productoId).ExecuteUpdateAsync(x => x
            .SetProperty(p => p.UmbralDescuento, configuracion.Umbral)
            .SetProperty(p => p.MontoDescuento, configuracion.Monto), ct) > 0;

    public async Task<FiltrosVentaDto> ObtenerFiltrosAsync(CancellationToken ct)
    {
        var categorias = await db.Categorias.OrderBy(x => x.Nombre)
            .Select(x => new FiltroCatalogoVentaDto(x.Id, x.Nombre)).ToListAsync(ct);
        var marcas = await db.Marcas.OrderBy(x => x.Nombre)
            .Select(x => new FiltroCatalogoVentaDto(x.Id, x.Nombre)).ToListAsync(ct);
        return new(categorias, marcas);
    }

    public async Task<IReadOnlyList<ClienteVentaDto>> ListarClientesAsync(CancellationToken ct)
    {
        var clientes = await ClientesActivos().ToListAsync(ct);
        return clientes.OrderBy(x => x.Nombre).ThenBy(x => x.Correo).ThenBy(x => x.Id).ToList();
    }

    private IQueryable<ClienteVentaDto> ClientesActivos(string? clienteId = null) =>
        from usuario in db.Users
        join asignacion in db.UserRoles on usuario.Id equals asignacion.UserId
        join rol in db.Roles on asignacion.RoleId equals rol.Id
        where rol.NormalizedName == "CLIENTE"
            && (clienteId == null || usuario.Id == clienteId)
            && !db.UsuariosDesactivados.Any(x => x.UsuarioId == usuario.Id)
        join persona in db.Personas on usuario.Id equals persona.UsuarioId into personas
        from persona in personas.DefaultIfEmpty()
        select VentaDtoMapper.ACliente(usuario.Id, usuario.Email, usuario.UserName, persona);

    public async Task<CatalogoVentaDto> ListarCatalogoAsync(CatalogoVentaFiltroDto filtro, int tamanoPagina, CancellationToken ct)
    {
        var consulta = db.Productos.AsNoTracking().Where(x => x.Variantes.Any() && x.UnidadesMedida.Any(u => u.EsPrincipal));
        if (!string.IsNullOrEmpty(filtro.Buscar))
        {
            var termino = filtro.Buscar.ToLowerInvariant();
            consulta = consulta.Where(x => x.Nombre.ToLower().Contains(termino)
                || x.Variantes.Any(v => v.Sku.ToLower().Contains(termino)));
        }
        if (filtro.Categoria is { } categoria)
            consulta = consulta.Where(x => x.Categorias.Any(c => c.CategoriaId == categoria));
        if (filtro.Marca is { } marca)
            consulta = consulta.Where(x => x.MarcaId == marca);

        var total = await consulta.CountAsync(ct);
        var paginas = Math.Max(1, (int)Math.Ceiling(total / (double)tamanoPagina));
        var pagina = Math.Min(filtro.Pagina, paginas);
        var productos = await consulta.OrderBy(x => x.Nombre).ThenBy(x => x.Id)
            .Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina)
            .Include(x => x.Marca).Include(x => x.Categorias).ThenInclude(x => x.Categoria)
            .Include(x => x.UnidadesMedida).ThenInclude(x => x.UnidadMedida)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.Atributo)
            .Include(x => x.Variantes).ThenInclude(x => x.Atributos).ThenInclude(x => x.ValorAtributo)
            .AsSplitQuery().ToListAsync(ct);
        return new(productos.Select(VentaDtoMapper.ACatalogo).ToList(), pagina, total, paginas);
    }

    public async Task<ResultadoVentaDto> RegistrarAsync(RegistrarVentaDto entrada,
        Func<IReadOnlyDictionary<Guid, DisponibilidadVentaDto>, ClienteVentaDto?, PreparacionVentaDto> preparar, CancellationToken ct)
    {
        try
        {
            await using var transaccion = await db.Database.BeginTransactionAsync(ct);
            var ids = entrada.Lineas.Select(x => x.VarianteId).Distinct().ToArray();

            // Comparte el bloqueo del agregado con la edición de productos y toma los productos en el mismo orden.
            await db.Productos.FromSqlInterpolated($"""
                SELECT * FROM productos
                WHERE "Id" IN (SELECT "ProductoId" FROM variantes WHERE "Id" = ANY({ids}))
                ORDER BY "Id" FOR UPDATE
                """).AsNoTracking().ToListAsync(ct);

            if (await BuscarRegistroAsync(entrada, ct) is { } registro)
                return registro;

            var cliente = entrada.ClienteId is { } clienteId
                ? await ClientesActivos(clienteId).SingleOrDefaultAsync(ct)
                : null;
            var variantes = await db.Variantes.Where(x => ids.Contains(x.Id))
                .Include(x => x.Producto).ThenInclude(x => x.UnidadesMedida).ThenInclude(x => x.UnidadMedida)
                .Include(x => x.Atributos).ThenInclude(x => x.Atributo)
                .Include(x => x.Atributos).ThenInclude(x => x.ValorAtributo)
                .AsSplitQuery().ToDictionaryAsync(x => x.Id, ct);
            var preparacion = preparar(variantes.ToDictionary(x => x.Key, x => VentaDtoMapper.ADisponibilidad(x.Value)), cliente);
            if (preparacion.Venta is not { } venta)
                return new(null, preparacion.Error, Conflicto: true);

            var nuevosStockBajo = new List<StockBajoDto>();
            foreach (var consumo in venta.Detalles.GroupBy(x => x.VarianteId))
            {
                var variante = variantes[consumo.Key];
                var anterior = variante.Stock;
                variante.Stock -= consumo.Sum(x => x.CantidadPrincipal);
                if (variante.Producto.StockMinimo is { } minimo && anterior > minimo && variante.Stock <= minimo)
                    nuevosStockBajo.Add(new(variante.ProductoId, variante.Producto.Nombre, variante.Sku, variante.Stock, minimo));
            }

            db.Ventas.Add(venta);
            await db.SaveChangesAsync(ct);
            await transaccion.CommitAsync(ct);
            return new(venta.Id, NuevosStockBajo: nuevosStockBajo);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "PK_ventas" })
        {
            return await BuscarRegistroAsync(entrada, ct) ??
                new(null, "No se pudo confirmar la venta. Vuelve a intentarlo.", Conflicto: true);
        }
        catch (Exception ex) when (ex is DbUpdateException or NpgsqlException)
        {
            // Si la conexión falla al confirmar, el identificador permite reintentar sin duplicar la venta.
            logger.LogError(ex, "Error al registrar la venta {VentaId}", entrada.Id);
            return new(null, "No se pudo confirmar la venta. Vuelve a intentarlo.");
        }
    }

    private async Task<ResultadoVentaDto?> BuscarRegistroAsync(RegistrarVentaDto entrada, CancellationToken ct)
    {
        var anterior = await db.Ventas.AsNoTracking().Where(x => x.Id == entrada.Id)
            .Select(x => new { x.Id, x.UsuarioId }).SingleOrDefaultAsync(ct);
        if (anterior is null)
            return null;

        return anterior.UsuarioId == entrada.UsuarioId
            ? new(anterior.Id)
            : new(null, "No se pudo registrar la venta con este identificador.", Conflicto: true);
    }

    public async Task<IReadOnlyList<ResumenVentaDto>> ListarRecientesAsync(int cantidad, CancellationToken ct) =>
        await db.Ventas.OrderByDescending(x => x.FechaUtc).ThenByDescending(x => x.Numero)
            .Take(cantidad).Select(VentaDtoMapper.ProyeccionResumen).ToListAsync(ct);

    public async Task<HistorialVentaDto> ListarHistorialAsync(DateOnly fecha, DateTime inicioUtc, DateTime finUtc,
        int pagina, int tamanoPagina, CancellationToken ct)
    {
        var consulta = db.Ventas.Where(x => x.FechaUtc >= inicioUtc && x.FechaUtc < finUtc);
        var resumen = await consulta.GroupBy(_ => 1)
            .Select(x => new { Cantidad = x.Count(), Importe = x.Sum(v => v.Total) }).SingleOrDefaultAsync(ct);
        var total = resumen?.Cantidad ?? 0;
        var paginas = Math.Max(1, (int)Math.Ceiling(total / (double)tamanoPagina));
        pagina = Math.Min(pagina, paginas);
        var ventas = await consulta.OrderByDescending(x => x.FechaUtc).ThenByDescending(x => x.Numero)
            .Skip((pagina - 1) * tamanoPagina).Take(tamanoPagina).Select(VentaDtoMapper.ProyeccionResumen).ToListAsync(ct);
        return new(fecha, ventas, pagina, paginas, total, resumen?.Importe ?? 0);
    }

    public async Task<TicketVentaDto?> ObtenerTicketAsync(Guid id, CancellationToken ct)
    {
        var venta = await db.Ventas.AsNoTracking().Include(x => x.Detalles).SingleOrDefaultAsync(x => x.Id == id, ct);
        return venta is null ? null : VentaDtoMapper.ATicket(venta);
    }
}
