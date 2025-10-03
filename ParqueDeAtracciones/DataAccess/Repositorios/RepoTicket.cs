using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoTicket(ContextoSQL context) : IRepoTicket
{
    public Guid CrearTicket(Ticket ticket)
    {
        throw new NotImplementedException();
    }

    public bool ExisteTicket(Guid qr)
    {
        throw new NotImplementedException();
    }

    public void EliminarTicket(Guid qr)
    {
        throw new NotImplementedException();
    }

    public void ModificarTicket(Guid qr, Ticket ticket)
    {
        throw new NotImplementedException();
    }

    public Ticket ObtenerTicketPorQr(Guid qr)
    {
        throw new NotImplementedException();
    }

    public List<Ticket> ObtenerTickets()
    {
        throw new NotImplementedException();
    }
}
