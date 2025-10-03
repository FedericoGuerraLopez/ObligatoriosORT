using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoPuntuacion() : IRepoPuntuacion
{
    public EstrategiaPuntuacion? ObtenerEstrategiaActiva()
    {
        return null;
    }

    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategia)
    {
        throw new NotImplementedException();
    }
}
