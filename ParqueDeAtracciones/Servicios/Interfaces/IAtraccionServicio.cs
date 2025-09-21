using Dominio;
using Modelos.Request;
using Modelos.Response;

namespace Servicios;

public interface IAtraccionServicio
{
    public Guid AgregarAtraccion(AtraccionRequest atraccion);
    public void EliminarAtraccion(Guid idAtraccion);
    public Atraccion ObtenerAtraccion(Guid idAtraccion);
    public int ObtenerAforoActual(Guid idAtraccion);
    public List<AtraccionResponse> ObtenerAtracciones();
    public void ModificarAtraccion(Guid id,AtraccionRequest atraccion);
    public int ObtenerCapacidadRestanteActual(Guid id);
    public int ObtenerCantidadDeIncidencias(Guid id);
    public void AgregarIncidenciaPorID(Guid id);
    public void EliminarIncidenciaPorID(Guid id);
    public void ModificarAforoActual(Guid id, AtraccionRequest atraccion);
}
