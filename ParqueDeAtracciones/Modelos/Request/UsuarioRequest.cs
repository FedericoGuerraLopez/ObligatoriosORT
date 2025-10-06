using Dominio;

namespace Modelos.Request;

public class UsuarioRequest(
    string nombre,
    string apellido,
    string email,
    string contrasena,
    List<RolRequest> roles,
    List<Guid>? ticketsIds)
{
    public string Nombre { get; set; } = nombre;
    public string Apellido { get; set; } = apellido;
    public string Email { get; set; } = email;
    public string Contrasena { get; set; } = contrasena;
    public List<RolRequest> Roles { get; set; } = roles;
    public List<Guid>? TicketsIds { get; set; } = ticketsIds ?? [];

    public Usuario ToEntity()
    {
        var usuarioDominio = new Usuario(Nombre, Apellido, Email, Contrasena);
        foreach(RolRequest rolRequest in Roles)
        {
            Rol? rol = ConvertirRol(rolRequest);
            usuarioDominio.AgregarRol(rol);
        }

        return usuarioDominio;
    }

    private Rol? ConvertirRol(RolRequest rol)
    {
        Rol? rolDominio = null;
        if(rol.Nombre.Equals("RolAdministrador"))
        {
            rolDominio = new RolAdministrador();
        }
        else if(rol.Nombre.Equals("RolOperadorDeAtracciones"))
        {
            rolDominio = new RolOperadorDeAtracciones();
        }
        else
        {
            DateTime? fecha = rol.Fecha;
            var membresia = rol.NivelMembresia;
            if(string.IsNullOrEmpty(membresia))
            {
                throw new ArgumentException("El rol Visitante requiere nivel de membresía");
            }

            if(fecha == null)
            {
                throw new ArgumentException("El rol Visitante requiere una fecha de nacimiento");
            }

            rolDominio = new RolVisitante(fecha.Value, membresia);
        }

        return rolDominio;
    }
}
