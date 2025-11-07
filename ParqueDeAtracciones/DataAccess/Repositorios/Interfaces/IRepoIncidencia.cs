using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoIncidencia
{
    public Guid CrearIncidencia(Incidencia incidencia);
    public void EliminarIncidencia(Guid incidenciaId);
    public Incidencia ObtenerIncidencia(Guid incidenciaId);
    public List<Incidencia> ObtenerIncidencias();
    public bool ExisteIncidencia(Guid incidenciaId);
}
