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
        throw new NotImplementedException();
    }

    public List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta)
    {
        throw new NotImplementedException();
    }

    public void AgregarMovimiento(PuntuacionHistorial item)
    {
        throw new NotImplementedException();
    }

    public void ActualizarSaldo(Guid usuarioId, int nuevoTotal)
    {
        throw new NotImplementedException();
    }

    public void GuardarCambios()
    {
        throw new NotImplementedException();
    }
}
