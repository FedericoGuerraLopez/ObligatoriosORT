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
        return _atraccionRepo.AgregarAtraccion(atraccion);
    }

    public void EliminarAtraccion(Guid idAtraccion)
    {
        _atraccionRepo.EliminarAtraccion(idAtraccion);
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        return _atraccionRepo.ObtenerAtraccion(idAtraccion);
    }

    public int ObtenerAforoActual(Guid idAtraccion)
    {
        return ObtenerAtraccion(idAtraccion).AforoActual;
    }

    public List<Atraccion> ObtenerAtracciones()
    {
        return _atraccionRepo.ObtenerAtracciones();
    }

    public void ModificarAtraccion(Guid id, AtraccionRequest atraccion)
    {
        // TODO
    }

    public int ObtenerCapacidadRestanteActual(Guid id)
    {
        Atraccion _atraccion = _atraccionRepo.ObtenerAtraccion(id);
        return _atraccion.CapacidadMaxima - _atraccion.AforoActual;
    }

    public int ObtenerCantidadDeIncidencias(Guid id)
    {
        return _atraccionRepo.ObtenerAtraccion(id).CantidadIncidencias;
    }

    public void AgregarIncidenciaPorID(Guid id)
    {
        _atraccionRepo.ObtenerAtraccion(id).CantidadIncidencias++;
    }

    public void EliminarIncidenciaPorID(Guid id)
    {
        _atraccionRepo.ObtenerAtraccion(id).CantidadIncidencias--;
    }

    public void ModificarAforoActual(Guid id, AtraccionRequest atraccion)
    {
        // TODO
    }
}
