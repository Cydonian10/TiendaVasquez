using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TiendaVasquez.Domain.DTOs.Administracion;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Infrastructure.Realtime;

[Authorize(Roles = "ADMIN")]
public class StockHub : Hub<IStockCliente>;

public interface IStockCliente
{
    Task StockBajo(IReadOnlyList<StockBajoDto> variantes);
}

public class AlertasStockSignalR(IHubContext<StockHub, IStockCliente> hub, ILogger<AlertasStockSignalR> logger) : IAlertasStock
{
    public async Task PublicarAsync(IReadOnlyList<StockBajoDto> variantes)
    {
        if (variantes.Count == 0)
            return;

        try
        {
            await hub.Clients.All.StockBajo(variantes).WaitAsync(TimeSpan.FromSeconds(2));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "La operación se guardó, pero no se pudo emitir el aviso de stock bajo.");
        }
    }
}
