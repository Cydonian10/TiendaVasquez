using TiendaVasquez.Domain.Common;
using TiendaVasquez.Domain.DTOs.Ventas;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Domain.UseCases.Ventas;

public class ConfigurarDescuentoVenta(IVentaRepository repositorio) : ICasoDeUso
{
    public Task<DescuentoProductoDto?> Obtener(Guid productoId, CancellationToken ct) =>
        repositorio.ObtenerConfiguracionAsync(productoId, ct);

    public async Task<IReadOnlyDictionary<string, string>?> Guardar(Guid productoId, ConfiguracionDescuentoDto configuracion, CancellationToken ct)
    {
        var errores = new Dictionary<string, string>();
        if (configuracion.Umbral is not { } umbral || umbral <= 0 || umbral > 99999999999999.9999m ||
            decimal.Round(umbral, 4) != umbral)
            errores[nameof(configuracion.Umbral)] = "Ingresa una cantidad positiva con hasta cuatro decimales.";

        if (configuracion.Monto is not { } monto || monto <= 0 || monto > 9999999999999999.99m ||
            decimal.Round(monto, 2) != monto)
            errores[nameof(configuracion.Monto)] = "Ingresa un monto positivo con hasta dos decimales.";

        if (errores.Count == 0 && !await repositorio.GuardarConfiguracionAsync(productoId, configuracion, ct))
            return null;

        return errores;
    }

    public Task<bool> Desactivar(Guid productoId, CancellationToken ct) =>
        repositorio.GuardarConfiguracionAsync(productoId, new(null, null), ct);
}
