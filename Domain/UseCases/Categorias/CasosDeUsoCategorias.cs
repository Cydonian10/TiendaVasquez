using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Domain.DTOs.Categorias;

namespace TiendaVasquez.Domain.UseCases.Categorias;

public class ListarCategorias(ICategoriaRepository repositorio) : ICasoDeUso
{
    public async Task<ListadoCategoriasDto> Ejecutar(string? buscar, int pagina, CancellationToken ct)
    {
        const int tamano = 10;
        buscar = string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim();
        pagina = Math.Clamp(pagina, 1, int.MaxValue / tamano);
        var (elementos, total) = await repositorio.ListarAsync(buscar, pagina, tamano, ct);
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)tamano));
        if (pagina > totalPaginas)
        {
            pagina = totalPaginas;
            (elementos, total) = await repositorio.ListarAsync(buscar, pagina, tamano, ct);
            totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)tamano));
        }
        return new(elementos, buscar, pagina, totalPaginas, total);
    }
}
public class ObtenerCategoria(ICategoriaRepository repositorio) : ICasoDeUso
{
    public Task<CategoriaDto?> Ejecutar(Guid id, CancellationToken ct) => repositorio.ObtenerAsync(id, ct);
}
public class GuardarCategoria(ICategoriaRepository repositorio) : ICasoDeUso
{
    public async Task<ResultadoCategoriaDto> Ejecutar(Guid? id, string? nombre, string? abreviacion, CancellationToken ct)
    {
        nombre = nombre?.Trim();
        abreviacion = abreviacion?.Trim();
        if (id.HasValue && await repositorio.ObtenerAsync(id.Value, ct) is null) return ResultadoCategoriaDto.NoEncontrado();
        var errores = new List<ErrorCategoriaDto>();
        if (string.IsNullOrWhiteSpace(nombre)) errores.Add(new("Nombre", "Ingresa un nombre."));
        else if (nombre.Length > 150) errores.Add(new("Nombre", "El nombre debe tener como máximo 150 caracteres."));
        else if (await repositorio.ExisteNombreAsync(nombre, id, ct)) errores.Add(new("Nombre", "Ya existe un registro con este nombre."));
        if (errores.Count > 0) return new(true, errores);
        var resultado = await repositorio.GuardarAsync(id, nombre!, abreviacion, ct);
        return resultado switch
        {
            ResultadoGuardarCatalogo.Guardado => ResultadoCategoriaDto.Exito(),
            ResultadoGuardarCatalogo.NoEncontrado => ResultadoCategoriaDto.NoEncontrado(),
            _ => new(true, [new("", "No se pudo guardar. Inténtalo nuevamente.")]),
        };
    }
}
public class EliminarCategoria(ICategoriaRepository repositorio) : ICasoDeUso
{
    public Task<ResultadoEliminacionCategoria> Ejecutar(Guid id, CancellationToken ct) => repositorio.EliminarAsync(id, ct);
}
