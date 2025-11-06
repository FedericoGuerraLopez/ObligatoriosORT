using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class IncidenciaServicio(IRepoIncidencia repoIncidencia) : IIncidenciaServicio
{
    public Guid CrearIncidencia(Incidencia incidencia)
    {
        ArgumentNullException.ThrowIfNull(incidencia);
        return repoIncidencia.CrearIncidencia(incidencia);
    }

    public void EliminarIncidencia(Guid incidenciaId)
    {
        if (!repoIncidencia.ExisteIncidencia(incidenciaId))
        {
            throw new KeyNotFoundException("No existe una incidencia con ese id");
        }

        repoIncidencia.EliminarIncidencia(incidenciaId);
    }

    public Incidencia ObtenerIncidencia(Guid incidenciaId)
    {
        if (!repoIncidencia.ExisteIncidencia(incidenciaId))
        {
            throw new KeyNotFoundException("No existe una incidencia con ese id");
        }

        return repoIncidencia.ObtenerIncidencia(incidenciaId);
    }

    public List<Incidencia> ObtenerIncidencias()
    {
        return repoIncidencia.ObtenerIncidencias();
    }
}
