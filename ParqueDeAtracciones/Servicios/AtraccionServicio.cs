using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
using Modelos.Response;

namespace Servicios;

public class AtraccionServicio : IAtraccionServicio
{
    private readonly IRepoAtraccion _atraccionRepo;

    public AtraccionServicio(IRepoAtraccion atraccionRepo)
    {
        _atraccionRepo = atraccionRepo;
    }

    public Guid AgregarAtraccion(Atraccion atraccion)
    {
        _atraccionRepo.AgregarAtraccion(atraccion);
        return Guid.NewGuid();
    }

    public void EliminarAtraccion(Guid idAtraccion)
    {
        // TODO: lógica de borrado
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        // TODO: lógica para devolver atracción
        return new Atraccion();
    }

    public int ObtenerAforoActual(Guid idAtraccion)
    {
        // TODO: lógica para calcular aforo
        return 0;
    }

    public List<AtraccionResponse> ObtenerAtracciones()
    {
        // TODO: lógica para listar atracciones
        return new List<AtraccionResponse>();
    }

    public void ModificarAtraccion(Guid id, AtraccionRequest atraccion)
    {
        // TODO
    }

    public int ObtenerCapacidadRestanteActual(Guid id)
    {
        // TODO
        return 0;
    }

    public int ObtenerCantidadDeIncidencias(Guid id)
    {
        // TODO
        return 0;
    }

    public void AgregarIncidenciaPorID(Guid id)
    {
        // TODO
    }

    public void EliminarIncidenciaPorID(Guid id)
    {
        // TODO
    }

    public void ModificarAforoActual(Guid id, AtraccionRequest atraccion)
    {
        // TODO
    }
}
