using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class AtraccionServicio(IRepoAtraccion atraccionRepo, IFechaHoraServicio fechaHoraServicio) : IAtraccionServicio
{
    public Guid AgregarAtraccion(Atraccion atraccion)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        if(atraccion.Nombre!.Equals(string.Empty))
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
        atraccion.Descripcion = atraccionCopiar.Descripcion;
        atraccion.CapacidadMaxima = atraccionCopiar.CapacidadMaxima;
        atraccion.AforoActual = atraccionCopiar.AforoActual;
        atraccion.Tipo = atraccionCopiar.Tipo;
        atraccion.EdadMinima = atraccionCopiar.EdadMinima;
        atraccionRepo.ModificarAtraccion(idAtraccion, atraccion);
    }

    public int ObtenerCapacidadRestanteActual(Guid id)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(id) ?? throw new KeyNotFoundException();
        return atraccion.CapacidadMaxima - atraccion.AforoActual;
    }

    public void AgregarIncidenciaPorID(Guid id)
    {
        throw new NotImplementedException();
    }

    public void EliminarIncidenciaPorID(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Incidencia> ObtenerIncidenciasPorAtraccion(Guid idAtraccion)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(idAtraccion) ?? throw new KeyNotFoundException();
        return atraccion.Incidencias;
    }

    public List<Incidencia> ObtenerIncidenciasActivas(Guid idAtraccion)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(idAtraccion) ?? throw new KeyNotFoundException();
        var fechaHoraActual = fechaHoraServicio.ObtenerAhora();
        return atraccion.ObtenerIncidenciasActivas(fechaHoraActual);
    }

    public bool TieneIncidenciasActivas(Guid idAtraccion)
    {
        Atraccion atraccion = atraccionRepo.ObtenerAtraccion(idAtraccion) ?? throw new KeyNotFoundException();
        var fechaHoraActual = fechaHoraServicio.ObtenerAhora();
        return atraccion.TieneIncidenciaActiva(fechaHoraActual);
    }

    public bool ExisteAtraccion(Guid idAtraccion)
    {
        return atraccionRepo.ExisteAtraccion(idAtraccion);
    }
}
