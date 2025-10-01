using Dominio;

namespace Servicios.Interfaces;

public interface ITicketServicio
{
    public Guid CrearTicket(Ticket ticket);
}
