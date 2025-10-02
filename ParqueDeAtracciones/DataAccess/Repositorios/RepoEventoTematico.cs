using System.Data.Entity;
using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoEventoTematico(ContextoSQL contexto) : IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico)
    {
        var existeId = contexto.Set<EventoTematico>()
            .AsNoTracking()
            .Any(e => e.Id == eventoTematico.Id);

        if (existeId)
        {
            throw new ArgumentException("Ya existe un evento temático con ese Id.");
        }

        contexto.Set<EventoTematico>().Add(eventoTematico);
        contexto.SaveChanges();
        return eventoTematico.Id;
    }

    public void EliminarEventoTematico(Guid idEvento)
    {
        throw new NotImplementedException();
    }

    public EventoTematico ObtenerEventoTematico(Guid idEvento)
    {
        var ev = contexto.Set<EventoTematico>().Find(idEvento);
        if(ev == null)
        {
            throw new KeyNotFoundException();
        }

        return ev;
    }

    public List<EventoTematico> ObtenerTodosLosEventosTematicos()
    {
        return contexto.Set<EventoTematico>()
            .AsQueryable()
            .ToList();
    }

    public bool NombreEnUso(string? nombre)
    {
        throw new NotImplementedException();
    }
}
