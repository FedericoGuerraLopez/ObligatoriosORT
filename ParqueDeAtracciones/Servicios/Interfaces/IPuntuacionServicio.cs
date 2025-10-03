using Dominio;

namespace Servicios.Interfaces;

public interface IPuntuacionServicio
{
    public void CambiarEstrategiaActiva(IEstrategiaPuntuacion estrategiaNueva);
    public IEstrategiaPuntuacion ObtenerEstrategiaActiva();
    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario);
}
