using Dominio;

namespace Modelos.Response;

public class RolResponse
{
    public RolResponse(RolAdministrador administrador)
    {
        Nombre = administrador.Nombre;
    }

    public RolResponse(RolOperadorDeAtracciones operador)
    {
        Nombre = operador.Nombre;
    }

    public RolResponse(RolVisitante visitante)
    {
        Nombre = visitante.Nombre;
        FechaNacimiento = visitante.FechaNacimiento;
        Membresia = visitante.NivelMembresia;
        Visita = visitante.Visita;
        Puntuacion = visitante.Puntuacion;
    }

    public string Nombre { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? Membresia { get; set; }
    public List<Visita>? Visita { get; set; }
    public int? Puntuacion { get; set; }
}
