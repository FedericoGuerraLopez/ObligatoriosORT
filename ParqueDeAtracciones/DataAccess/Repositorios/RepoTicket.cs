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
        return context.Set<Ticket>().Any(t => t.Id == qr);
    }

    public void EliminarTicket(Guid qr)
    {
        try
        {
            Ticket ticket = ObtenerTicketPorQr(qr);
            context.Set<Ticket>().Remove(ticket);
            context.SaveChanges();
        }
        catch(DbUpdateException e)
        {
            throw new DbUpdateException(e.Message);
        }
    }

    public void ModificarTicket(Guid qr, Ticket ticket)
    {
        try
        {
            Ticket ticketExistente = ObtenerTicketPorQr(qr);
            ticketExistente.Tipo = ticket.Tipo;
            ticketExistente.FechaDeVisita = ticket.FechaDeVisita;
            if (ticket.EventoTematico != null)
            {
                context.Set<EventoTematico>().Add(ticket.EventoTematico);
            }

            ticketExistente.EventoTematico = ticket.EventoTematico;
            context.SaveChanges();
        }
        catch(DbUpdateException e)
        {
            throw new DbUpdateException(e.Message);
        }
    }

    public Ticket ObtenerTicketPorQr(Guid qr)
    {
        Ticket? ticket = context.Set<Ticket>().Find(qr);

        if(ticket is null)
        {
            throw new KeyNotFoundException($"No se encontró el ticket {qr}.");
        }

        return ticket;
    }

    public List<Ticket> ObtenerTickets()
    {
        return context.Set<Ticket>().AsQueryable<Ticket>().ToList();
    }
}
