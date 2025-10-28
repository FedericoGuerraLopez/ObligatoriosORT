using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoPuntuacion(ContextoSQL context) : IRepoPuntuacion
{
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
        var saldo = context.SaldosPuntos
            .AsNoTracking()
            .FirstOrDefault(s => s.UsuarioId == idUsuario);

        return saldo?.Total ?? 0;
    }

    public List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta)
    {
        IQueryable<PuntuacionHistorial> q = context.PuntuacionHistorial.AsNoTracking()
            .Where(h => h.UsuarioId == usuarioId);

        if (desde.HasValue)
        {
            q = q.Where(h => h.FechaHora >= desde.Value);
        }

        if (hasta.HasValue)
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
        var saldo = context.SaldosPuntos.FirstOrDefault(s => s.UsuarioId == usuarioId);
        if (saldo is null)
        {
            saldo = new SaldoPuntos { UsuarioId = usuarioId, Total = nuevoTotal };
            context.SaldosPuntos.Add(saldo);
        }
        else
        {
            saldo.Total = nuevoTotal;
        }
    }

    public void GuardarCambios()
    {
        context.SaveChanges();
    }
}
