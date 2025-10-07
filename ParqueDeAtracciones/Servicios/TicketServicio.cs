using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class TicketServicio(
    IRepoTicket repoTicket,
    IRepoUsuario repoUsuario,
    ISesionServicio sesionServicio,
    IEventosTematicosServicio eventosTematicosServicio) : ITicketServicio
{
    public Guid CrearTicketParaUsuarioAutenticado(Ticket ticket, Guid? eventoTematicoId, Guid token)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        Usuario usuario = ObtenerYValidarUsuarioAutenticado(token);
        ValidarYCompletarTicket(ticket, eventoTematicoId);
        Guid ticketId = PersistirTicket(ticket);
        AsociarTicketAUsuario(ticket, usuario);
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

    private Usuario ObtenerYValidarUsuarioAutenticado(Guid token)
    {
        Usuario usuario = sesionServicio.ObtenerUsuarioIdPorToken(token);

        if(!repoUsuario.ExisteUsuario(usuario.Nfc))
        {
            throw new KeyNotFoundException("No se encontró el usuario");
        }

        return usuario;
    }

    private void ValidarYCompletarTicket(Ticket ticket, Guid? eventoTematicoId)
    {
        if(ticket.Tipo == "Evento Especial")
        {
            ValidarYAsignarEventoEspecial(ticket, eventoTematicoId);
        }
        else if(ticket.Tipo == "General")
        {
            ValidarTicketGeneral(ticket, eventoTematicoId);
        }
    }

    private void ValidarYAsignarEventoEspecial(Ticket ticket, Guid? eventoTematicoId)
    {
        ValidarQueSeEspecificoEvento(eventoTematicoId);
        EventoTematico eventoReal = ObtenerEventoReal(eventoTematicoId!.Value);
        ValidarFechaTicketConEvento(ticket, eventoReal);
        eventosTematicosServicio.DecrementarAforoEvento(eventoReal.Id);
        ticket.EventoTematico = eventoReal;
    }

    private void ValidarTicketGeneral(Ticket ticket, Guid? eventoTematicoId)
    {
        if(eventoTematicoId.HasValue)
        {
            throw new InvalidOperationException(
                "Un ticket de tipo 'General' no debe tener un evento temático asociado.");
        }

        if(ticket.EventoTematico != null)
        {
            throw new InvalidOperationException(
                "Un ticket de tipo 'General' no puede tener un EventoTematico asignado.");
        }
    }

    private void ValidarQueSeEspecificoEvento(Guid? eventoTematicoId)
    {
        if(!eventoTematicoId.HasValue)
        {
            throw new InvalidOperationException(
                "Un ticket de tipo 'Evento Especial' debe especificar un evento temático.");
        }
    }

    private EventoTematico ObtenerEventoReal(Guid eventoId)
    {
        try
        {
            return eventosTematicosServicio.ObtenerEventoTematico(eventoId);
        }
        catch(KeyNotFoundException)
        {
            throw new InvalidOperationException("El evento temático no existe en el sistema.");
        }
    }

    private void ValidarFechaTicketConEvento(Ticket ticket, EventoTematico evento)
    {
        if(ticket.FechaDeVisita.Date != evento.FechaHora.Date)
        {
            throw new ArgumentException(
                $"La fecha del ticket ({ticket.FechaDeVisita:yyyy-MM-dd}) " +
                $"debe coincidir con la fecha del evento ({evento.FechaHora:yyyy-MM-dd}).");
        }
    }

    private Guid PersistirTicket(Ticket ticket)
    {
        return repoTicket.CrearTicket(ticket);
    }

    private void AsociarTicketAUsuario(Ticket ticket, Usuario usuario)
    {
        Usuario usuarioActualizado = repoUsuario.ObtenerUsuarioPorID(usuario.Nfc);
        usuarioActualizado.AgregarTicket(ticket);
        repoUsuario.ModificarUsuario(usuario.Nfc, usuarioActualizado);
    }
}
