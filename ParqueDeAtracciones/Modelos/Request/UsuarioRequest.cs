using Dominio;

namespace Modelos.Request;

public class UsuarioRequest
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public string Contrasena { get; set; }
    public List<RolRequest> Roles { get; set; }
    public List<Guid>? TicketsIds { get; set; }

    public UsuarioRequest(
        string nombre,
        string apellido,
        string email,
        string contrasena,
        List<RolRequest> roles,
        List<Guid>? ticketsIds)
    {
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Contrasena = contrasena;
        Roles = roles;
        TicketsIds = ticketsIds ?? [];
    }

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

            if(fecha != null)
            {
                rolDominio = new RolVisitante(fecha.Value, membresia);
            }
        }

        return rolDominio;
    }
}
