using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoEventoTematico(ContextoSQL contexto) : IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico)
    {
        var existeId = contexto.Set<EventoTematico>()
            .AsNoTracking()
            .Any(e => e.Id == eventoTematico.Id);

        if(existeId)
        {
            throw new ArgumentException("Ya existe un evento temático con ese Id.");
        }

        if(NombreEnUso(eventoTematico.Nombre))
        {
            throw new ArgumentException("Ya existe un evento temático con ese nombre.");
        }

        contexto.Set<EventoTematico>().Add(eventoTematico);
        contexto.SaveChanges();
        return eventoTematico.Id;
    }

    public void EliminarEventoTematico(Guid idEvento)
    {
        try
        {
            EventoTematico ev = ObtenerEventoTematico(idEvento);
            contexto.Set<EventoTematico>().Remove(ev);
            contexto.SaveChanges();
        }
        catch(DbUpdateException e)
        {
            throw new DbUpdateException(e.Message, e);
        }
    }

    public EventoTematico ObtenerEventoTematico(Guid idEvento)
    {
        EventoTematico? ev = contexto.Set<EventoTematico>()
            .Include(e => e.Atracciones)
            .FirstOrDefault(e => e.Id == idEvento);
        if(ev == null)
        {
            throw new KeyNotFoundException();
        }

        return ev;
    }

    public List<EventoTematico> ObtenerTodosLosEventosTematicos()
    {
        return contexto.Set<EventoTematico>()
            .Include(e => e.Atracciones)
            .ToList();
    }

    public bool NombreEnUso(string? nombre)
    {
        if(string.IsNullOrWhiteSpace(nombre))
        {
            return false;
        }

        return contexto.Set<EventoTematico>()
            .Any(e => e.Nombre == nombre);
    }

    public void DecrementarAforoEvento(Guid eventoId)
    {
        EventoTematico? evento = contexto.Set<EventoTematico>().Find(eventoId);

        if(evento == null)
        {
            throw new KeyNotFoundException($"No se encontró el evento con ID {eventoId}");
        }

        evento.Aforo = evento.Aforo - 1;

        contexto.SaveChanges();
    }
}
