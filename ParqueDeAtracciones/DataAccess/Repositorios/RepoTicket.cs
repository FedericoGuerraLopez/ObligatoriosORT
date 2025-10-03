using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess.Repositorios;

public class RepoTicket(ContextoSQL context) : IRepoTicket
{
    public Guid CrearTicket(Ticket ticket)
    {
        try
        {
            context.Tickets.Add(ticket);
            context.SaveChanges();
        }
        catch(Exception ex)
        {
            throw new DbUpdateException(ex.Message);
        }

        return ticket.Id;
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
        return context.Set<Ticket>().AsQueryable<Ticket>().ToList();
    }
}
