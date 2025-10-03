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
        var estrategia = repoPuntuacion.ObtenerEstrategiaActiva();
        if(estrategia == null)
        {
            throw new InvalidOperationException("No existe el estrategia Activa");
        }

        return estrategia;
    }

    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario)
    {
        var estrategia = repoPuntuacion.ObtenerEstrategiaActiva();
        if(estrategia == null)
        {
            throw new InvalidOperationException("No existe el estrategia Activa");
        }

        estrategia.CalcularPuntuacion(atraccion, usuario);
        return 150;
    }
}
