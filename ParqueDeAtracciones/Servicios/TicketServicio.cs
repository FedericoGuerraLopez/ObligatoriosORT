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
