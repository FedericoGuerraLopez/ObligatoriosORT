using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoIncidencia(ContextoSQL context) : IRepoIncidencia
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
        return context.Set<Incidencia>()
            .ToList();
    }

    public bool ExisteIncidencia(Guid incidenciaId)
    {
        throw new NotImplementedException();
    }
}
