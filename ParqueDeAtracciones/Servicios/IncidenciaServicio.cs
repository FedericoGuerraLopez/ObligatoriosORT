using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class IncidenciaServicio(IRepoIncidencia repoIncidencia) : IIncidenciaServicio
{
    public Guid CrearIncidencia(Incidencia incidencia)
    {
        throw new NotImplementedException();
    }

    public void EliminarIncidencia(Guid incidenciaId)
    {
        throw new NotImplementedException();
    }

    public Incidencia ObtenerIncidencia(Guid incidenciaId)
    {
        throw new NotImplementedException();
    }

    public List<Incidencia> ObtenerIncidencias()
    {
        throw new NotImplementedException();
    }
}
