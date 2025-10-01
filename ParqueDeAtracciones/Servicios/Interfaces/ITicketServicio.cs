using Dominio;

namespace Servicios.Interfaces;

public interface ITicketServicio
{
    public Guid CrearTicket(Ticket ticket);
    public void EliminarTicket(Guid id);
}
