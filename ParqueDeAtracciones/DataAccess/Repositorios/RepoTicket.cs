using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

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
        return context.Set<Ticket>().Any(t => t.Id == qr);
    }

    public Ticket ObtenerTicketPorQr(Guid qr)
    {
        Ticket? ticket = context.Set<Ticket>()
            .Include(t => t.EventoTematico)
            .ThenInclude(e => e!.Atracciones)
            .FirstOrDefault(t => t.Id == qr);

        if(ticket is null)
        {
            throw new KeyNotFoundException($"No se encontró el ticket {qr}.");
        }

        return ticket;
    }

    public List<Ticket> ObtenerTickets()
    {
        return context.Set<Ticket>()
            .Include(t => t.EventoTematico)
            .ThenInclude(e => e!.Atracciones)
            .ToList();
    }
}
