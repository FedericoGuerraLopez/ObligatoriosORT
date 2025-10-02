using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoEventoTematico(ContextoSQL contexto) : IRepoEventoTematico
{
    public Guid AgregarEventoTematico(EventoTematico eventoTematico)
    {
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }

    public bool NombreEnUso(string? nombre)
    {
        throw new NotImplementedException();
    }
}
