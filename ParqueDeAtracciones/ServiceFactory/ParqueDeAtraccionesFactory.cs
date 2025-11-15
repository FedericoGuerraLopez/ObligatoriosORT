using System.Diagnostics.CodeAnalysis;
using DataAccess;
using DataAccess.Repositorios;
using DataAccess.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Servicios;
using Servicios.Interfaces;

namespace ServiceFactory;

[ExcludeFromCodeCoverage]
public static class ParqueDeAtraccionesFactory
{
    public static void AddServices(this IServiceCollection serviceCollection, IConfiguration configuration)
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

        // Repos
        serviceCollection.AddScoped<IRepoFechaHora, RepoFechaHora>();
        serviceCollection.AddScoped<IRepoAtraccion, RepoAtraccion>();
        serviceCollection.AddScoped<IRepoEventoTematico, RepoEventoTematico>();
        serviceCollection.AddScoped<IRepoUsuario, RepoUsuario>();
        serviceCollection.AddScoped<IRepoVisita, RepoVisita>();
        serviceCollection.AddScoped<IRepoTicket, RepoTicket>();
        serviceCollection.AddScoped<IRepoSesion, RepoSesion>();
        serviceCollection.AddScoped<IRepoPuntuacion, RepoPuntuacion>();
        serviceCollection.AddScoped<IRepoRecompensa, RepoRecompensa>();
        serviceCollection.AddScoped<IRepoCanje, RepoCanje>();
        serviceCollection.AddScoped<IRepoIncidencia, RepoIncidencia>();

        // Infra
        serviceCollection.AddSingleton<Func<DateTime>>(() => DateTime.UtcNow);

        // Servicios
        serviceCollection.AddScoped<IFechaHoraServicio, FechaHoraServicio>();
        serviceCollection.AddScoped<IAtraccionServicio, AtraccionServicio>();
        serviceCollection.AddScoped<IEventosTematicosServicio, EventosTematicosServicio>();
        serviceCollection.AddScoped<ISesionServicio, SesionServicio>();
        serviceCollection.AddScoped<IUsuarioServicio, UsuarioServicio>();
        serviceCollection.AddScoped<IVisitaServicio, VisitaServicio>();
        serviceCollection.AddScoped<ITicketServicio, TicketServicio>();
        serviceCollection.AddScoped<IPuntuacionServicio, PuntuacionServicio>();
        serviceCollection.AddScoped<IRecompensaServicio, RecompensaServicio>();
        serviceCollection.AddScoped<IIncidenciaServicio, IncidenciaServicio>();
        serviceCollection.AddScoped<IEstrategiaLogic, EstrategiaLogic>();

        serviceCollection.AddDbContext<ContextoSQL>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
    }
}
