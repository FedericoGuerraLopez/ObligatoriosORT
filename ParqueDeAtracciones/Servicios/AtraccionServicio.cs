using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
using Modelos.Response;
using Servicios.Interfaces;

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
        ArgumentNullException.ThrowIfNull(atraccion);
        if(atraccion.Nombre.Equals(string.Empty))
        {
            throw new ArgumentException("El nombre no puede ser vacio");
        }

        if(_atraccionRepo.NombreEnUso(atraccion.Nombre))
        {
            throw new ArgumentException("El nombre ya esta en uso");
        }

        return _atraccionRepo.AgregarAtraccion(atraccion);
    }

    public void EliminarAtraccion(Guid idAtraccion)
    {
        _atraccionRepo.EliminarAtraccion(idAtraccion);
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        Atraccion? atraccion = _atraccionRepo.ObtenerAtraccion(idAtraccion);
        if(atraccion == null)
        {
            throw new KeyNotFoundException();
        }

        return atraccion;
    }

    public int ObtenerAforoActual(Guid idAtraccion)
    {
        return ObtenerAtraccion(idAtraccion).AforoActual;
    }

    public List<Atraccion> ObtenerAtracciones()
    {
        return _atraccionRepo.ObtenerAtracciones();
    }

    public void ModificarAtraccion(Guid idAtraccion, Atraccion atraccionCopiar)
    {
        Atraccion atraccion = _atraccionRepo.ObtenerAtraccion(idAtraccion) ?? throw new KeyNotFoundException();
        atraccion.Nombre = atraccionCopiar.Nombre;
        atraccion.Descripcion = atraccionCopiar.Descripcion;
        atraccion.AforoActual = atraccionCopiar.AforoActual;
        atraccion.CantidadIncidencias = atraccionCopiar.CantidadIncidencias;
        atraccion.CapacidadMaxima = atraccionCopiar.CapacidadMaxima;
        atraccion.Tipo = atraccionCopiar.Tipo;
        atraccion.EdadMinima = atraccionCopiar.EdadMinima;
    }

    public int ObtenerCapacidadRestanteActual(Guid id)
    {
        Atraccion atraccion = _atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        return atraccion.CapacidadMaxima - atraccion.AforoActual;
    }

    public int ObtenerCantidadDeIncidencias(Guid id)
    {
        Atraccion atraccion = _atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        return atraccion.CantidadIncidencias;
    }

    public void AgregarIncidenciaPorID(Guid id)
    {
        Atraccion atraccion = _atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        atraccion.CantidadIncidencias++;
    }

    public void EliminarIncidenciaPorID(Guid id)
    {
        Atraccion atraccion = _atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        atraccion.CantidadIncidencias--;
    }

    public void ModificarAforoActual(Guid id, Atraccion atraccionCopiar)
    {
        Atraccion atraccion = _atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        atraccion.AforoActual = atraccionCopiar.AforoActual;
    }
}
