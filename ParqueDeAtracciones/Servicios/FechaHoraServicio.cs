using DataAccess.Repositorios.Interfaces;
using Servicios.Interfaces;

namespace Servicios;

public class FechaHoraServicio(IRepoFechaHora repoObject, Func<DateTime> func) : IFechaHoraServicio
{
    public bool EsConfigurada()
    {
        throw new NotImplementedException();
    }

    public DateTime ObtenerAhora()
    {
        throw new NotImplementedException();
    }

    public void ConfigurarAhora(DateTime nuevaFecha)
    {
        throw new NotImplementedException();
    }
}
