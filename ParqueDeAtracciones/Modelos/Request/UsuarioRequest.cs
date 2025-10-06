using Dominio;

namespace Modelos.Request;

public class UsuarioRequest
{
    public UsuarioRequest(string nombre, string apellido, string email, string contrasena, List<RolRequest> roles)
    {
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Contrasena = contrasena;
        Roles = roles;
    }

    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public string Contrasena { get; set; }
    public List<RolRequest> Roles { get; set; }

    public Usuario ToEntity()
    {
        var usuarioDominio = new Usuario(Nombre, Apellido, Email, Contrasena);
        for(var i = 0; i < Roles.Count; i++)
        {
            Rol? rol = ConvertirRol(Roles[i]);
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
