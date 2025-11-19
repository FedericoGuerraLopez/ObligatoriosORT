using Dominio;

namespace Modelos.Response;

public class UsuarioResponse
{
    public UsuarioResponse(Usuario usuario)
    {
        Id = usuario.Nfc;
        Nombre = usuario.Nombre;
        Apellido = usuario.Apellido;
        Email = usuario.Correo;
        Roles = ConvertirRolARolResponse(usuario.Roles);
        Tickets = ConvertirTicketResponse(usuario.Tickets);
        Visitas = ConvertirVisitasResponse(usuario.Visitas);
        Puntos = 0;
    }

    public UsuarioResponse(Usuario usuario, int puntos)
    {
        Id = usuario.Nfc;
        Nombre = usuario.Nombre;
        Apellido = usuario.Apellido;
        Email = usuario.Correo;
        Roles = ConvertirRolARolResponse(usuario.Roles);
        Tickets = ConvertirTicketResponse(usuario.Tickets);
        Visitas = ConvertirVisitasResponse(usuario.Visitas);
        Puntos = puntos;
    }

    public Guid Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Email { get; set; }
    public List<RolResponse> Roles { get; set; }
    public List<TicketResponse> Tickets { get; set; }
    public List<VisitaResponse> Visitas { get; set; }
    public int Puntos { get; set; }

    private List<RolResponse> ConvertirRolARolResponse(List<Rol> roles)
    {
        var retorno = new List<RolResponse>();

        foreach(Rol r in roles)
        {
            RolResponse rolResponse = r switch
            {
                RolAdministrador admin => new RolResponse(admin),
                RolOperadorDeAtracciones operador => new RolResponse(operador),
                RolVisitante visitante => new RolResponse(visitante),
                _ => throw new ArgumentOutOfRangeException()
            };

            retorno.Add(rolResponse);
        }

        return retorno;
    }

    private List<TicketResponse> ConvertirTicketResponse(List<Ticket> tickets)
    {
        return tickets.Select(t => new TicketResponse(t)).ToList();
    }

    private List<VisitaResponse> ConvertirVisitasResponse(List<Visita> visitas)
    {
        return visitas.Select(v => new VisitaResponse(v)).ToList();
    }
}
