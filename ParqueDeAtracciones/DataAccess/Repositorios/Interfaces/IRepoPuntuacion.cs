using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoPuntuacion
{
    string ObtenerEstrategiaActiva();
    void CambiarEstrategiaActiva(IEstrategiaPuntuacion estrategia);
}
