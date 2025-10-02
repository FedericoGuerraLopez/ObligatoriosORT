using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoEventoTematico(ContextoSQL contexto) : IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico)
    {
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
        throw new NotImplementedException();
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
