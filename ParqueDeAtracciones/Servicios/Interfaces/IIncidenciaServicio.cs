using Dominio;

namespace Servicios.Interfaces;

public interface IIncidenciaServicio
{
    Guid CrearIncidencia(Incidencia incidencia);
    void EliminarIncidencia(Guid incidenciaId);
    Incidencia ObtenerIncidencia(Guid incidenciaId);
    List<Incidencia> ObtenerIncidencias();
}
