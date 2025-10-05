using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class UsuarioServicio(IRepoUsuario usuarioRepositorio, IFechaHoraServicio fechaHora) : IUsuarioServicio
{
    public Guid CrearUsuario(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        if(usuario.Correo != null && usuarioRepositorio.EmailEnUso(usuario.Correo))
        {
            throw new InvalidOperationException("El email ya existe");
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
}
