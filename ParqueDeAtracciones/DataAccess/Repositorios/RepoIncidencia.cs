using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoIncidencia(ContextoSQL context) : IRepoIncidencia
{
    public Guid CrearIncidencia(Incidencia incidencia)
    {
        try
        {
            context.Incidencias.Add(incidencia);
            context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new DbUpdateException(ex.Message);
        }

        return incidencia.Id;
    }

    public void EliminarIncidencia(Guid incidenciaId)
    {
        throw new NotImplementedException();
    }

    public Incidencia ObtenerIncidencia(Guid incidenciaId)
    {
        Incidencia? incidencia = context.Set<Incidencia>()
            .FirstOrDefault(i => i.Id == incidenciaId);

        if (incidencia is null)
        {
            throw new KeyNotFoundException($"No se encontró una Incidencia con ese id.");
        }

        return incidencia;
    }

    public List<Incidencia> ObtenerIncidencias()
    {
        return context.Set<Incidencia>()
            .ToList();
    }

    public bool ExisteIncidencia(Guid incidenciaId)
    {
        throw new NotImplementedException();
    }
}
