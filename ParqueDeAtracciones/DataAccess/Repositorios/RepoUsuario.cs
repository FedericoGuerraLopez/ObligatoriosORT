using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoUsuario(ContextoSQL context) : IRepoUsuario
{
    public Guid CrearUsuario(Usuario usuario)
    {
        var existeId = context.Set<Usuario>()
            .AsNoTracking()
            .Any(u => u.Nfc == usuario.Nfc);
        if(existeId)
        {
            throw new ArgumentException("Ya existe un usuario con ese Id (Nfc).");
        }

        context.Set<Usuario>().Add(usuario);
        context.SaveChanges();
        return usuario.Nfc;
    }

    public bool EmailEnUso(string email)
    {
        return context.Set<Usuario>()
            .AsNoTracking()
            .Any(u => u.Correo != null && u.Correo.ToLower() == email.ToLower());
    }

    public void EliminarUsuario(Guid id)
    {
        Usuario? existente = context.Set<Usuario>().Find(id);
        if(existente is null)
        {
            throw new KeyNotFoundException($"No se encontró el usuario {id}.");
        }

        context.Set<Usuario>().Remove(existente);
        context.SaveChanges();
    }

    public bool ExisteUsuario(Guid id)
    {
        return context.Set<Usuario>()
            .AsNoTracking()
            .Any(u => u.Nfc == id);
    }

    public Usuario ObtenerUsuarioPorID(Guid id)
    {
        Usuario? u = context.Set<Usuario>()
            .Include(u => u.Roles)
            .Include(u => u.Tickets).ThenInclude(t => t.EventoTematico).ThenInclude(e => e!.Atracciones)
            .Include(u => u.Visitas)
            .FirstOrDefault(u => u.Nfc == id);

        if(u is null)
        {
            throw new KeyNotFoundException($"No se encontró el usuario {id}.");
        }

        return u;
    }

    public List<Usuario> ObtenerUsuarios()
    {
        return context.Set<Usuario>()
            .Include(u => u.Roles)
            .Include(u => u.Tickets).ThenInclude(t => t.EventoTematico).ThenInclude(e => e!.Atracciones)
            .Include(u => u.Visitas)
            .ToList();
    }

    public void ModificarUsuario(Guid id, Usuario usuario)
    {
        Usuario? existente = context.Set<Usuario>()
            .Include(u => u.Roles)
            .FirstOrDefault(u => u.Nfc == id);
        if(!string.Equals(existente!.Correo, usuario.Correo, StringComparison.OrdinalIgnoreCase)
           && EmailEnUso(usuario.Correo!))
        {
            throw new ArgumentException("El correo ya está en uso.");
        }

        existente.Nombre = usuario.Nombre;
        existente.Apellido = usuario.Apellido;
        existente.Correo = usuario.Correo;
        existente.Contrasena = usuario.Contrasena;
        existente.Tickets = usuario.Tickets;
        context.SaveChanges();
    }
}
