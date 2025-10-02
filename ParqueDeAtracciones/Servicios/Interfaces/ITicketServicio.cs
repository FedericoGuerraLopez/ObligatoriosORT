using Dominio;

namespace Servicios.Interfaces;

public interface ITicketServicio
{
    public Guid CrearTicket(Ticket ticket);
    public void EliminarTicket(Guid qr);
    public void ModificarTicket(Guid qr, Ticket ticket);
    public Ticket ObtenerTicketPorQr(Guid qr);
    public List<Ticket> ObtenerTickets();
}
