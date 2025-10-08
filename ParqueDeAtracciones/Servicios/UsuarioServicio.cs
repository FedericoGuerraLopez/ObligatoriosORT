using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class UsuarioServicio(
    IRepoUsuario usuarioRepositorio,
    IFechaHoraServicio fechaHora,
    ITicketServicio ticketServicio) : IUsuarioServicio
{
    public Guid CrearUsuario(Usuario usuario, List<Guid>? ticketsIds)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        if(usuario.Correo != null && usuarioRepositorio.EmailEnUso(usuario.Correo))
        {
            throw new InvalidOperationException("El email ya existe");
        }

        if(ticketsIds != null && ticketsIds.Count > 0)
        {
            ValidarYAgregarTickets(usuario, ticketsIds);
        }

        return usuarioRepositorio.CrearUsuario(usuario);
    }

    public void EliminarUsuario(Guid id)
    {
        if(!usuarioRepositorio.ExisteUsuario(id))
        {
            throw new InvalidOperationException($"El usuario con ID {id} no existe");
        }

        usuarioRepositorio.EliminarUsuario(id);
    }

    public void ModificarUsuario(Guid id, Usuario usuario)
    {
        if(!usuarioRepositorio.ExisteUsuario(id))
        {
            throw new InvalidOperationException($"El usuario con ID {id} no existe");
        }

        Usuario usuarioAModificar = usuarioRepositorio.ObtenerUsuarioPorID(id);
        usuarioAModificar.Nombre = usuario.Nombre;
        usuarioAModificar.Apellido = usuario.Apellido;
        usuarioAModificar.Contrasena = usuario.Contrasena;
        usuarioAModificar.Roles = usuario.Roles;
        usuarioRepositorio.ModificarUsuario(id, usuarioAModificar);
    }

    public Usuario ObtenerUsuarioPorID(Guid id)
    {
        if(!usuarioRepositorio.ExisteUsuario(id))
        {
            throw new InvalidOperationException($"El usuario con ID {id} no existe");
        }

        return usuarioRepositorio.ObtenerUsuarioPorID(id);
    }

    public List<Usuario> ObtenerUsuarios()
    {
        return usuarioRepositorio.ObtenerUsuarios();
    }

    public bool TieneTicketValidoParaAtraccion(Guid usuarioId, Guid atraccionId)
    {
        if(!usuarioRepositorio.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        Usuario usuario = usuarioRepositorio.ObtenerUsuarioPorID(usuarioId);
        DateTime ahora = fechaHora.ObtenerAhora();

        if(usuario.Tickets == null || usuario.Tickets.Count == 0)
        {
            throw new InvalidOperationException("El usuario no posee tickets.");
        }

        foreach(Ticket ticket in usuario.Tickets)
        {
            if(ticket.Tipo == "General")
            {
                if(ticket.FechaDeVisita == default || ticket.FechaDeVisita.Date == ahora.Date)
                {
                    return true;
                }
            }

            if(ticket.Tipo == "Evento Especial")
            {
                if(ticket.EventoTematico != null)
                {
                    var mismaFecha = ticket.EventoTematico.FechaHora.Date == ahora.Date;

                    if(mismaFecha)
                    {
                        var incluida = ticket.EventoTematico.Atracciones.Any(a => a.Id == atraccionId);

                        if(incluida)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        throw new InvalidOperationException("El usuario no posee un ticket válido para esta atracción y fecha.");
    }

    public List<Usuario> ObtenerTop10VisitantesDelDia()
    {
        DateTime hoyInicio = fechaHora.ObtenerAhora().Date;
        DateTime hoyFin = hoyInicio.AddDays(1);

        List<Usuario>? todosLosUsuarios = usuarioRepositorio.ObtenerUsuarios();

        var visitantesConPuntosDelDia = todosLosUsuarios
            .Where(u => u.Roles.OfType<RolVisitante>().Any())
            .Select(u => new
            {
                Usuario = u,
                PuntosDelDia = u.Roles.OfType<RolVisitante>()
                    .FirstOrDefault()?
                    .Visita?
                    .Where(v => v.FechaVisita >= hoyInicio && v.FechaVisita < hoyFin)
                    .Sum(v => v.Puntuacion) ?? 0
            })
            .Where(x => x.PuntosDelDia > 0)
            .OrderByDescending(x => x.PuntosDelDia)
            .Take(10)
            .Select(x => x.Usuario)
            .ToList();

        return visitantesConPuntosDelDia;
    }

    private void ValidarYAgregarTickets(Usuario usuario, List<Guid> ticketsIds)
    {
        foreach(Guid ticketId in ticketsIds)
        {
            Ticket ticketReal;
            try
            {
                ticketReal = ticketServicio.ObtenerTicketPorQr(ticketId);
            }
            catch(InvalidOperationException)
            {
                throw new InvalidOperationException(
                    $"El ticket con ID {ticketId} no existe en el sistema.");
            }

            usuario.AgregarTicket(ticketReal);
        }
    }
}
