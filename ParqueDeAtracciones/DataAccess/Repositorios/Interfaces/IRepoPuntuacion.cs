using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoPuntuacion
{
    IEstrategiaPuntuacion? ObtenerEstrategiaActiva();
    void CambiarEstrategiaActiva(IEstrategiaPuntuacion estrategia);
}
