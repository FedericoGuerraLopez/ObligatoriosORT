using Dominio;
using Modelos.Request;

namespace Servicios.Interfaces;

public interface IUsuarioServicio
{
    public Guid CrearUsuario(Usuario usuario, List<Guid>? ticketsIds);
    public void ModificarUsuario(Guid id, Usuario usuario);
    public Usuario ObtenerUsuarioPorID(Guid id);
    public List<Usuario> ObtenerUsuarios();
    public bool ExisteUsuario(Guid id);
    public bool TieneTicketValidoParaAtraccion(Guid usuarioId, Guid atraccionId);
    List<Usuario> ObtenerTop10VisitantesDelDia();
    public Guid RegistrarVisitante(UsuarioRequest req);
}
