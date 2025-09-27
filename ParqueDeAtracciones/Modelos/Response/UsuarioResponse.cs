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
            RolResponse rolResponse = r switch
            {
                RolAdministrador admin => new RolResponse(admin),
                RolOperadorDeAtracciones operador => new RolResponse(operador),
                RolVisitante visitante => new RolResponse(visitante),
                _ => throw new ArgumentException("Rol desconocido")
            };

            retorno.Add(rolResponse);
        }

        return retorno;
    }
}
