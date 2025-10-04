using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoPuntuacion(ContextoSQL context) : IRepoPuntuacion
{
    public EstrategiaPuntuacion? ObtenerEstrategiaActiva()
    {
        return null;
    }

    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategia)
    {
        context.Set<EstrategiaPuntuacion>().Add(estrategia);
        context.SaveChanges();
    }
}
