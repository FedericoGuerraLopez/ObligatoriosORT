using Dominio;

namespace Servicios.Interfaces;

public interface ITicketServicio
{
    public Guid CrearTicketParaUsuarioAutenticado(Ticket ticket, Guid? eventoTematicoId, Guid token);
    public Ticket ObtenerTicketPorQr(Guid qr);
    public List<Ticket> ObtenerTickets();
}
