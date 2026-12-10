namespace TiendaVasquez.Domain.Common;

public interface ICasoDeUso;

public static class RegistroCasosDeUso
{
    public static IServiceCollection AddCasosDeUso(this IServiceCollection services)
    {
        var tipos = typeof(ICasoDeUso)
            .Assembly.GetTypes()
            .Where(tipo =>
                tipo.IsClass
                && !tipo.IsAbstract
                && !tipo.ContainsGenericParameters
                && typeof(ICasoDeUso).IsAssignableFrom(tipo)
            );

        foreach (var tipo in tipos)
            services.AddScoped(tipo);

        return services;
    }
}
