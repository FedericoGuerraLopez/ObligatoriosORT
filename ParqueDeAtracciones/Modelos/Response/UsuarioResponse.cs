using Dominio;

namespace Modelos.Response;

public class UsuarioResponse
{
    public UsuarioResponse(Usuario usuario)
    {
        Nombre = usuario.Nombre;
        Apellido = usuario.Apellido;
        Email = usuario.Correo;
        Roles = ConvertirRolARolResponse(usuario.Roles);
    }

    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Email { get; set; }
    public List<RolResponse> Roles { get; set; }

    private List<RolResponse> ConvertirRolARolResponse(List<Rol> roles)
    {
        var retorno = new List<RolResponse>();

        foreach (var r in roles)
        {
            RolResponse rolResponse = null!;

            if (r is RolAdministrador admin)
            {
                rolResponse = new RolResponse(admin);
            }
            else if (r is RolOperadorDeAtracciones operador)
            {
                rolResponse = new RolResponse(operador);
            }
            else if (r is RolVisitante visitante)
            {
                rolResponse = new RolResponse(visitante);
            }

            retorno.Add(rolResponse);
        }

        return retorno;
    }
}
