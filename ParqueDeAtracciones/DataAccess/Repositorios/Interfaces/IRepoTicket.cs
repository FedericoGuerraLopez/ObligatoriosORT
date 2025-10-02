using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoTicket
{
    public Guid CrearTicket(Ticket ticket);
}
