using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class AtraccionServicio(IRepoAtraccion atraccionRepo) : IAtraccionServicio
{
    public Guid AgregarAtraccion(Atraccion atraccion)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        if(atraccion.Nombre.Equals(string.Empty))
        {
            throw new ArgumentException("El nombre no puede ser vacio");
        }

        if(atraccionRepo.NombreEnUso(atraccion.Nombre))
        {
            throw new ArgumentException("El nombre ya esta en uso");
        }

        return atraccionRepo.AgregarAtraccion(atraccion);
    }

    public void EliminarAtraccion(Guid idAtraccion)
    {
        atraccionRepo.EliminarAtraccion(idAtraccion);
    }

    public Atraccion ObtenerAtraccion(Guid idAtraccion)
    {
        Atraccion? atraccion = atraccionRepo.ObtenerAtraccion(idAtraccion);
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
        return atraccionRepo.ObtenerAtracciones();
    }

    public void ModificarAtraccion(Guid idAtraccion, Atraccion atraccionCopiar)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(idAtraccion) ?? throw new KeyNotFoundException();
        atraccion.Nombre = atraccionCopiar.Nombre;
        atraccion.Descripcion = atraccionCopiar.Descripcion;
        atraccion.AforoActual = atraccionCopiar.AforoActual;
        atraccion.CantidadIncidencias = atraccionCopiar.CantidadIncidencias;
        atraccion.CapacidadMaxima = atraccionCopiar.CapacidadMaxima;
        atraccion.Tipo = atraccionCopiar.Tipo;
        atraccion.EdadMinima = atraccionCopiar.EdadMinima;
        atraccionRepo.ModificarAtraccion(idAtraccion, atraccion);
    }

    public int ObtenerCapacidadRestanteActual(Guid id)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        return atraccion.CapacidadMaxima - atraccion.AforoActual;
    }

    public int ObtenerCantidadDeIncidencias(Guid id)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        return atraccion.CantidadIncidencias;
    }

    public void EliminarIncidenciaPorID(Guid id)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        atraccion.CantidadIncidencias--;
    }

    public void AgregarIncidenciaPorID(Guid id)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        atraccion.CantidadIncidencias++;
    }

    public void ModificarAforoActual(Guid id, Atraccion atraccionCopiar)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        atraccion.AforoActual = atraccionCopiar.AforoActual;
    }
}
