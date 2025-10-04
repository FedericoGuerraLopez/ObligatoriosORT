using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class TicketServicio(IRepoTicket repoTicket, IRepoUsuario repoUsuario, ISesionServicio sesionServicio) : ITicketServicio
{
    public Guid CrearTicketParaUsuarioAutenticado(Ticket ticket, Guid token)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        Usuario usuario = sesionServicio.ObtenerUsuarioIdPorToken(token);
        if(!repoUsuario.ExisteUsuario(usuario.Nfc))
        {
            throw new KeyNotFoundException($"No se encontró el usuario {usuario.Nfc}.");
        }

        Guid ticketId = repoTicket.CrearTicket(ticket);
        Usuario usuarioActualizado = repoUsuario.ObtenerUsuarioPorID(usuario.Nfc);
        usuarioActualizado.AgregarTicket(ticket);
        repoUsuario.ModificarUsuario(usuario.Nfc, usuarioActualizado);
        return ticketId;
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
        return repoTicket.ObtenerTickets();
    }
}
