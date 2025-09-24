using DataAccess.Repositorios.Interfaces;
using Servicios.Interfaces;

namespace Servicios;

public class FechaHoraServicio(IRepoFechaHora repo, Func<DateTime> reloj) : IFechaHoraServicio
{
    public bool EsConfigurada()
    {
        return repo.ObtenerFechaHoraConfigurada().HasValue;
    }

    public DateTime ObtenerAhora()
    {
        return repo.ObtenerFechaHoraConfigurada() ?? reloj();
    }

    public void ConfigurarAhora(DateTime nuevaFecha)
    {
        throw new NotImplementedException();
    }
}
