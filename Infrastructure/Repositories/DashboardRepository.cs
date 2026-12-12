using Microsoft.EntityFrameworkCore;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.Repository;
using TiendaVasquez.Infrastructure.Persistence;

namespace TiendaVasquez.Infrastructure.Repositories;

public class DashboardRepository(ApplicationDbContext db) : IDashboardRepository
{
    public async Task<IReadOnlyList<VentasDiaDto>> VentasPorDiaAsync(DateTime inicioUtc, DateTime finUtc, string zona, CancellationToken ct) =>
        await db.Database.SqlQuery<VentasDiaDto>($"""
            SELECT date_trunc('day', "FechaUtc" AT TIME ZONE {zona}) AS "Dia",
                SUM("Total") AS "Importe", COUNT(*)::int AS "Cantidad"
            FROM ventas
            WHERE "FechaUtc" >= {inicioUtc} AND "FechaUtc" < {finUtc}
            GROUP BY 1
            """).ToListAsync(ct);

    public async Task<CostosVentaDto> CostosVentaAsync(DateTime inicioUtc, DateTime finUtc, CancellationToken ct) =>
        await Detalles(inicioUtc, finUtc).GroupBy(_ => 1).Select(g => new CostosVentaDto(
            g.Sum(x => x.CostoUnitarioPrincipal != null ? x.Subtotal - x.Descuento : 0),
            g.Sum(x => (x.CostoUnitarioPrincipal ?? 0) * x.CantidadPrincipal),
            g.Count(x => x.CostoUnitarioPrincipal != null),
            g.Count(x => x.CostoUnitarioPrincipal == null))).SingleOrDefaultAsync(ct) ?? new(0, 0, 0, 0);

    public async Task<InventarioDto> InventarioAsync(CancellationToken ct) =>
        await db.Variantes.GroupBy(_ => 1).Select(g => new InventarioDto(
            g.Sum(x => (x.PrecioCompra ?? 0) * x.Stock),
            g.Count(x => x.PrecioCompra != null && x.Stock > 0),
            g.Count(x => x.PrecioCompra == null && x.Stock > 0))).SingleOrDefaultAsync(ct) ?? new(0, 0, 0);

    public async Task<IReadOnlyList<ProductoVendidoDto>> MasVendidosAsync(DateTime inicioUtc, DateTime finUtc, CancellationToken ct) =>
        await db.Database.SqlQuery<ProductoVendidoDto>($"""
            SELECT MAX(d."Producto") AS "Nombre", COUNT(DISTINCT d."VentaId")::int AS "Ventas",
                SUM(d."Subtotal" - d."Descuento") AS "Importe"
            FROM ventas AS v
            JOIN venta_detalles AS d ON d."VentaId" = v."Id"
            LEFT JOIN variantes AS variante ON variante."Id" = d."VarianteId"
            WHERE v."FechaUtc" >= {inicioUtc} AND v."FechaUtc" < {finUtc}
            GROUP BY COALESCE(d."ProductoId", variante."ProductoId"),
                CASE WHEN COALESCE(d."ProductoId", variante."ProductoId") IS NULL THEN d."Producto" END
            ORDER BY "Ventas" DESC, "Importe" DESC, "Nombre"
            LIMIT 10
            """).ToListAsync(ct);

    public async Task<EstadoStockBajoDto> StockBajoAsync(CancellationToken ct)
    {
        var consulta = db.Variantes.Where(x => x.Producto.StockMinimo != null && x.Stock <= x.Producto.StockMinimo);
        var filas = await consulta.OrderBy(x => x.Stock).ThenBy(x => x.Sku).Take(30)
            .Select(x => new StockBajoDto(x.ProductoId, x.Producto.Nombre, x.Sku, x.Stock, x.Producto.StockMinimo!.Value,
                x.Producto.UnidadesMedida.Where(u => u.EsPrincipal).Select(u => u.UnidadMedida.Nombre).FirstOrDefault()))
            .ToListAsync(ct);
        return new(await consulta.CountAsync(ct), filas);
    }

    private IQueryable<Domain.Entities.DetalleVenta> Detalles(DateTime inicioUtc, DateTime finUtc) =>
        db.Ventas.Where(x => x.FechaUtc >= inicioUtc && x.FechaUtc < finUtc).SelectMany(x => x.Detalles);
}
