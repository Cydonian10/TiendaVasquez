using TiendaVasquez.Domain.DTOs.Tienda;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Mappers;

public static class TiendaMapper
{
    private static readonly (string Nombre, string Imagen, string[] Terminos)[] Rubros =
    [
        ("Soldadura", "soldadura", ["soldad", "electrodo", "soldar"]),
        ("Pernos y fijaciones", "pernos", ["perno", "tornillo", "tuerca", "arandela", "fijacion"]),
        ("Discos de corte", "discos", ["disco", "abrasivo"]),
        ("Maquinaria agrícola", "agricola", ["cosechadora", "tractor", "agrícola", "agricola"]),
        ("Herramientas", "herramientas", ["taladro", "herramienta", "atornillador"]),
        ("Protección personal", "proteccion", ["casco", "protección personal", "epp", "lentes de seguridad"])
    ];

    public static TiendaViewModel APortada(IReadOnlyList<ArticuloDto> datos)
    {
        var productos = datos.Select(AProducto).ToArray();
        var categorias = productos.SelectMany(p => p.Categorias).Distinct().Order().ToArray();
        var porId = productos.ToDictionary(p => p.Id);
        var vendidos = datos.Where(p => p.Vendido > 0).OrderByDescending(p => p.Vendido)
            .Take(12).Select(p => porId[p.Id]).ToArray();
        var rubros = Rubros.Select(r => new RubroModel(r.Nombre, $"/tienda/{r.Imagen}.webp",
            productos.Where(p => Coincide(p.Nombre, r.Terminos) || p.Categorias.Any(c => Coincide(c, r.Terminos)))
                .Select(p => p.Id).ToArray())).ToArray();
        return new(productos, categorias, vendidos, rubros);
    }

    private static ArticuloModel AProducto(ArticuloDto producto)
    {
        var imagen = Url(producto.Imagen) ?? producto.Variantes.Select(v => Url(v.Imagen)).FirstOrDefault(x => x != null)
            ?? Foto(producto.Nombre) ?? producto.Categorias.Select(Foto).FirstOrDefault(x => x != null)
            ?? "/tienda/reserva.webp";
        return new(producto.Id, producto.Nombre, producto.Marca, imagen, producto.Descripcion, producto.Categorias,
            producto.Variantes.Select(v => new VarianteTiendaModel(v.Id, v.Sku, Url(v.Imagen) ?? imagen,
                string.IsNullOrWhiteSpace(v.Atributos) ? v.Sku : v.Atributos, v.Precio, decimal.Floor(v.Stock))).ToArray());
    }

    private static string? Url(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim().TrimStart('~');

    private static bool Coincide(string texto, string[] terminos) =>
        terminos.Any(t => texto.Contains(t, StringComparison.OrdinalIgnoreCase));

    private static string? Foto(string texto)
    {
        foreach (var rubro in Rubros)
            if (Coincide(texto, rubro.Terminos))
                return $"/tienda/{rubro.Imagen}.webp";
        return null;
    }
}
