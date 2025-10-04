using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoTicket
{
    public Guid CrearTicket(Ticket ticket);
    public bool ExisteTicket(Guid qr);
    public void EliminarTicket(Guid qr);
    public void ModificarTicket(Guid qr, Ticket ticket);
    public Ticket ObtenerTicketPorQr(Guid qr);
    public List<Ticket> ObtenerTickets();
}
