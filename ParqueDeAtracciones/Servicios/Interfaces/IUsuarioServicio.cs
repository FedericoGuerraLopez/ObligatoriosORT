using Dominio;

namespace Servicios.Interfaces;

public interface IUsuarioServicio
{
    public Guid CrearUsuario(Usuario usuario, List<Guid>? ticketsIds);
    public void EliminarUsuario(Guid id);
    public void ModificarUsuario(Guid id, Usuario usuario);
    public Usuario ObtenerUsuarioPorID(Guid id);
    public List<Usuario> ObtenerUsuarios();

    public bool TieneTicketValidoParaAtraccion(Guid usuarioId, Guid atraccionId);
    List<Usuario> ObtenerTop10VisitantesDelDia();
}
