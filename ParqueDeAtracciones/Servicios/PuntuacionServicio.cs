using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class PuntuacionServicio(IRepoPuntuacion repoPuntuacion) : IPuntuacionServicio
{
    public void CambiarEstrategiaActiva(IEstrategiaPuntuacion estrategiaNueva)
    {
        ArgumentNullException.ThrowIfNull(estrategiaNueva);
        repoPuntuacion.CambiarEstrategiaActiva(estrategiaNueva);
    }

    public IEstrategiaPuntuacion ObtenerEstrategiaActiva()
    {
        return repoPuntuacion.ObtenerEstrategiaActiva();
    }

    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario)
    {
        throw new NotImplementedException();
    }
}
