using System.Text;
using TiendaVasquez.Domain.DTOs.Productos;

namespace TiendaVasquez.Domain.Productos;

internal sealed class ProductoInvalidoException(string campo, string mensaje) : ArgumentException(mensaje)
{
    public string Campo { get; } = campo;
}

internal static class ValidacionProducto
{
    public static void ValidarDatos(DatosProductoDto m)
    {
        if (string.IsNullOrWhiteSpace(m.Nombre) || m.Nombre.Length > 150)
            throw new ProductoInvalidoException("nombre", "Ingresa un nombre válido de hasta 150 caracteres.");
        if (!m.Nombre.Normalize(NormalizationForm.FormD).Any(char.IsAsciiLetterOrDigit))
            throw new ProductoInvalidoException("nombre", "El nombre debe contener letras o números para generar el SKU.");
        if (string.IsNullOrWhiteSpace(m.Marca) || m.Marca.Length > 150)
            throw new ProductoInvalidoException("marca", "Ingresa una marca válida de hasta 150 caracteres.");
        if ((m.Categoria?.Length ?? 0) > 150)
            throw new ProductoInvalidoException("categoria", "La categoría debe tener como máximo 150 caracteres.");
        if (m.Variantes.Count is < 1 or > 200 || m.Unidades.Count > 100)
            throw new ProductoInvalidoException("", "Revisa las unidades y las variantes ingresadas.");
        if (m.UnidadPrincipal == Guid.Empty)
            throw new ProductoInvalidoException("principal", "Selecciona una unidad principal.");
        ValidarStockMinimo(m.StockMinimo);
        var unidadesVistas = new HashSet<Guid> { m.UnidadPrincipal };
        for (var i = 0; i < m.Unidades.Count; i++)
        {
            var unidad = m.Unidades[i];
            if (unidad.Id == Guid.Empty || !unidadesVistas.Add(unidad.Id))
                throw new ProductoInvalidoException($"unidades.{i}.id", "Selecciona una unidad diferente para cada fila.");
            if (unidad.Factor <= 0 || decimal.Round(unidad.Factor, 4) != unidad.Factor)
                throw new ProductoInvalidoException($"unidades.{i}.factor", "Ingresa un factor mayor que cero con hasta 4 decimales.");
        }
        for (var i = 0; i < m.Variantes.Count; i++)
        {
            var variante = m.Variantes[i];
            if (variante.Precio < 0 || decimal.Round(variante.Precio, 2) != variante.Precio)
                throw new ProductoInvalidoException($"variantes.{i}.precio", "Ingresa un precio no negativo con hasta 2 decimales.");
            if (!PrecioCompraValido(variante.PrecioCompra))
                throw new ProductoInvalidoException($"variantes.{i}.precioCompra", "Ingresa un precio de compra válido con hasta 2 decimales.");
            if (variante.Stock < 0 || decimal.Round(variante.Stock, 4) != variante.Stock)
                throw new ProductoInvalidoException($"variantes.{i}.stock", "Ingresa un stock no negativo con hasta 4 decimales.");
            if (variante.Atributos.Count > 20)
                throw new ProductoInvalidoException("", "Revisa los atributos de las variantes.");
            for (var j = 0; j < variante.Atributos.Count; j++)
            {
                var atributo = variante.Atributos[j];
                if (string.IsNullOrWhiteSpace(atributo.Nombre) || atributo.Nombre.Length > 150)
                    throw new ProductoInvalidoException($"atributos.{j}.nombre", "Ingresa un atributo de hasta 150 caracteres.");
                if (string.IsNullOrWhiteSpace(atributo.Valor) || atributo.Valor.Length > 150)
                    throw new ProductoInvalidoException($"atributos.{j}.valores", "Cada valor es obligatorio y debe tener como máximo 150 caracteres.");
            }
        }
    }

    internal static void ValidarReferencias(ProductoEntrada entrada)
    {
        ValidarStockMinimo(entrada.StockMinimo);
        if (string.IsNullOrWhiteSpace(entrada.Nombre)) throw new ProductoInvalidoException("", "El nombre es obligatorio.");
        if (entrada.Unidades.Count(x => x.EsPrincipal) != 1 || entrada.Unidades.Any(x => x.FactorConversion <= 0 || (x.EsPrincipal && x.FactorConversion != 1)) || entrada.Unidades.Select(x => x.UnidadMedidaId).Distinct().Count() != entrada.Unidades.Count)
            throw new ProductoInvalidoException("", "Se requiere una sola unidad principal con factor 1 y factores positivos, sin unidades repetidas.");
        if (entrada.Variantes.Count == 0 || entrada.Variantes.Any(x => x.Precio < 0 || x.Stock < 0 || !PrecioCompraValido(x.PrecioCompra)))
            throw new ProductoInvalidoException("", "Se requiere al menos una variante con precio y stock no negativos.");
        if (entrada.Categorias.Distinct().Count() != entrada.Categorias.Count || entrada.Variantes.Any(x => x.Atributos.Select(a => a.AtributoId).Distinct().Count() != x.Atributos.Count))
            throw new ProductoInvalidoException("", "No se pueden repetir categorías ni atributos de una variante.");
        if (entrada.Variantes.Select(x => Firma(x.Atributos)).Distinct(StringComparer.Ordinal).Count() != entrada.Variantes.Count)
            throw new ProductoInvalidoException("", "Las variantes no pueden tener la misma combinación de atributos.");
    }

    private static void ValidarStockMinimo(decimal? minimo)
    {
        if (minimo is { } cantidad && (cantidad < 0 || cantidad > 99999999999999.9999m || decimal.Round(cantidad, 4) != cantidad))
            throw new ProductoInvalidoException("stockMinimo", "Ingresa un mínimo no negativo con hasta cuatro decimales.");
    }

    private static bool PrecioCompraValido(decimal? precio) => precio is null ||
        (precio.Value >= 0 && precio.Value <= 9999999999999999.99m && decimal.Round(precio.Value, 2) == precio.Value);

    public static string Firma(IEnumerable<AtributoVarianteEntrada> atributos) => string.Join(";", atributos
        .OrderBy(x => x.AtributoId).Select(x => $"{x.AtributoId:D}:{x.ValorAtributoId:D}"));
}
