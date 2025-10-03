using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class PuntuacionServicio() : IPuntuacionServicio
{
    public void CambiarEstrategiaActiva(IEstrategiaPuntuacion estrategiaNueva)
    {
        ArgumentNullException.ThrowIfNull(estrategiaNueva);
    }

    public IEstrategiaPuntuacion ObtenerEstrategiaActiva()
    {
        throw new NotImplementedException();
    }

    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario)
    {
        throw new NotImplementedException();
    }
}
