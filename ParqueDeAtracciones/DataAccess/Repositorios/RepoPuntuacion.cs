using System.Data.Entity;
using DataAccess.Repositorios.Interfaces;
using Dominio;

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
        context.EstrategiaActiva.Add(estrategia);
        context.SaveChanges();
    }
}
