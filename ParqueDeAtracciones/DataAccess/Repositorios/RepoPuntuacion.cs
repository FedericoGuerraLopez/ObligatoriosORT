using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoPuntuacion(ContextoSQL context) : IRepoPuntuacion
{
    public EstrategiaActivaConfig? ObtenerConfigEstrategiaActiva()
    {
        return context.EstrategiaActivaConfigs
            .AsNoTracking()
            .FirstOrDefault();
    }

    public void GuardarConfigEstrategiaActiva(EstrategiaActivaConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        var existente = context.EstrategiaActivaConfigs.FirstOrDefault();

        if (existente == null)
        {
            // Primera vez: crear registro
            config.Id = 1; // Siempre usa Id = 1
            context.EstrategiaActivaConfigs.Add(config);
        }
        else
        {
            // Actualizar existente
            existente.TipoEstrategia = config.TipoEstrategia;
            existente.IdentificadorEstrategia = config.IdentificadorEstrategia;
            existente.ConfiguracionJson = config.ConfiguracionJson;
            existente.ActualizadoEn = DateTime.Now;
        }

        context.SaveChanges();
    }

    public EstrategiaPuntuacion? ObtenerEstrategiaActiva()
    {
        return context.EstrategiaActiva.AsNoTracking().FirstOrDefault();
    }

    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategia)
    {
        ArgumentNullException.ThrowIfNull(estrategia);

        var prev = context.EstrategiaActiva.ToList();
        if(prev.Any())
        {
            context.EstrategiaActiva.RemoveRange(prev);
        }

        context.EstrategiaActiva.Add(estrategia);

        context.SaveChanges();
    }

    public int ObtenerSaldo(Guid idUsuario)
    {
        var visitante = context.Usuarios
            .Include(u => u.Roles)
            .AsNoTracking()
            .Where(u => u.Nfc == idUsuario)
            .Select(u => u.Roles.OfType<RolVisitante>().FirstOrDefault())
            .FirstOrDefault();

        return visitante?.Puntuacion ?? 0;
    }

    public List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta)
    {
        IQueryable<PuntuacionHistorial> q = context.PuntuacionHistorial.AsNoTracking()
            .Where(h => h.UsuarioId == usuarioId);

        if(desde.HasValue)
        {
            q = q.Where(h => h.FechaHora >= desde.Value);
        }

        if(hasta.HasValue)
        {
            q = q.Where(h => h.FechaHora <= hasta.Value);
        }

        return q.OrderByDescending(h => h.FechaHora).ToList();
    }

    public void AgregarMovimiento(PuntuacionHistorial item)
    {
        ArgumentNullException.ThrowIfNull(item);
        context.PuntuacionHistorial.Add(item);
    }

    public void ActualizarSaldo(Guid usuarioId, int nuevoTotal)
    {
        var usuario = context.Usuarios
                          .Include(u => u.Roles)
                          .FirstOrDefault(u => u.Nfc == usuarioId)
                      ?? throw new InvalidOperationException("El usuario no existe.");

        var visitante = usuario.Roles.OfType<RolVisitante>().FirstOrDefault()
                        ?? throw new InvalidOperationException("El usuario no es visitante.");

        visitante.Puntuacion = nuevoTotal;
    }

    public void GuardarCambios()
    {
        context.SaveChanges();
    }
}
