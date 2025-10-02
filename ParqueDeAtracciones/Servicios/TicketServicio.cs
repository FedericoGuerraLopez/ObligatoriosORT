using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class TicketServicio(IRepoTicket repoTicket) : ITicketServicio
{
    public Guid CrearTicket(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        return repoTicket.CrearTicket(ticket);
    }

    public void EliminarTicket(Guid qr)
    {
        if(!repoTicket.ExisteTicket(qr))
        {
            throw new InvalidOperationException("El ticket no existe");
        }

        repoTicket.EliminarTicket(qr);
    }

    public void ModificarTicket(Guid qr, Ticket ticket)
    {
        if(!repoTicket.ExisteTicket(qr))
        {
            throw new InvalidOperationException("El ticket no existe");
        }

        Ticket ticketAModificar = repoTicket.ObtenerTicketPorQr(qr);
        try
        {
            ticketAModificar.Tipo = ticket.Tipo;
            ticketAModificar.FechaDeVisita = ticket.FechaDeVisita;
            ticketAModificar.EventoTematico = ticket.EventoTematico;
            repoTicket.ModificarTicket(qr, ticketAModificar);
        }
        catch(Exception ex)
        {
            throw new InvalidOperationException("No podes modificar el ticket con esos datos", ex);
        }
    }

    public Ticket ObtenerTicketPorQr(Guid qr)
    {
        if(!repoTicket.ExisteTicket(qr))
        {
            throw new InvalidOperationException("El ticket no existe");
        }

        return repoTicket.ObtenerTicketPorQr(qr);
    }

    public List<Ticket> ObtenerTickets()
    {
        throw new NotImplementedException();
    }
}
