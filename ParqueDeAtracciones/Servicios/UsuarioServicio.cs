using DataAccess.Repositorios.Interfaces;
using Dominio;
using Modelos.Request;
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
            if(ticket.TipoEntrada == "General")
            {
                if(ticket.FechaDeVisita == default || ticket.FechaDeVisita.Date == ahora.Date)
                {
                    return true;
                }
            }

            if(ticket.TipoEntrada == "Evento Especial")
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

        var todosLosUsuarios = usuarioRepositorio.ObtenerUsuarios();

        var visitantesConPuntosDelDia = todosLosUsuarios
            .Where(u => u.Roles.OfType<RolVisitante>().Any())
            .Select(u => new
            {
                Usuario = u,
                PuntosDelDia = u.Visitas
                    .Where(v => v.FechaVisita >= hoyInicio && v.FechaVisita < hoyFin)
                    .Sum(v => v.Puntuacion)
            })
            .Where(x => x.PuntosDelDia > 0)
            .OrderByDescending(x => x.PuntosDelDia)
            .Take(10)
            .Select(x => x.Usuario)
            .ToList();

        return visitantesConPuntosDelDia;
    }

    public Guid RegistrarVisitante(UsuarioRequest req)
    {
        ArgumentNullException.ThrowIfNull(req);

        if(req.Roles is null || req.Roles.Count != 1 ||
           !string.Equals(req.Roles[0].Nombre, "RolVisitante", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Solo se permite registrarse como visitante.");
        }

        var usuario = req.ToEntity();
        return CrearUsuario(usuario, null);
    }

    public bool ExisteUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        return false;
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
