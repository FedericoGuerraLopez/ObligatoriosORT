using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoPuntuacion() : IRepoPuntuacion
{
    public IEstrategiaPuntuacion? ObtenerEstrategiaActiva()
    {
        return null;
    }

    public void CambiarEstrategiaActiva(IEstrategiaPuntuacion estrategia)
    {
        throw new NotImplementedException();
    }
}
