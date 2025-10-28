using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoPuntuacion
{
    EstrategiaPuntuacion? ObtenerEstrategiaActiva();
    void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategia);

    int ObtenerSaldo(Guid idUsuario);
}
