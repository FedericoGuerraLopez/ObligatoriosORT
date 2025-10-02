using System.Diagnostics.CodeAnalysis;
using DataAccess.Repositorios;
using DataAccess.Repositorios.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Servicios;
using Servicios.Interfaces;

namespace ServiceFactory;
[ExcludeFromCodeCoverage]

public static class ParqueDeAtraccionesFactory
{
    public static void AddServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IRepoFechaHora, RepoFechaHora>();
        serviceCollection.AddScoped<IFechaHoraServicio>(sp =>
            new FechaHoraServicio(
                sp.GetRequiredService<IRepoFechaHora>(),
                () => DateTime.Now)); // FechaHoraPorDefecto

        serviceCollection.AddScoped<IAtraccionServicio, AtraccionServicio>();
        serviceCollection.AddScoped<IEventosTematicosServicio, EventosTematicosServicio>();
        serviceCollection.AddScoped<IFechaHoraServicio, FechaHoraServicio>();
        serviceCollection.AddScoped<ISesionServicio, SesionServicio>();
    }
}
