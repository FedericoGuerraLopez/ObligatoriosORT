using Dominio;

namespace Servicios.Interfaces;

public interface IAtraccionServicio
{
    public Guid AgregarAtraccion(Atraccion atraccion);
    public void EliminarAtraccion(Guid idAtraccion);
    public Atraccion ObtenerAtraccion(Guid idAtraccion);
    public bool ExisteAtraccion(Guid idAtraccion);
    public int ObtenerAforoActual(Guid idAtraccion);
    public List<Atraccion> ObtenerAtracciones();
    public void ModificarAtraccion(Guid id, Atraccion atraccion);
    public int ObtenerCapacidadRestanteActual(Guid id);
    public void AgregarIncidenciaPorID(Guid id);
    public void EliminarIncidenciaPorID(Guid id);
    public List<Incidencia> ObtenerIncidenciasPorAtraccion(Guid idAtraccion);
    public List<Incidencia> ObtenerIncidenciasActivas(Guid idAtraccion);
    public bool TieneIncidenciasActivas(Guid idAtraccion);
}
