using System.Diagnostics.CodeAnalysis;
using Dominio;

namespace EstrategiaPorAtraccion;

[ExcludeFromCodeCoverage]
public class PuntuacionHora : EstrategiaPuntuacion
{
    public override string Nombre => "PorHora";

    public int HoraInicio { get; set; } = 11;
    public int HoraFin { get; set; } = 20;
    public int PuntosBase { get; set; } = 500;
    public double Multiplicador { get; set; } = 2.0;

    public PuntuacionHora()
    {
        Id = Guid.NewGuid();
    }

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        ArgumentNullException.ThrowIfNull(usuario);

        var horaActual = ObtenerFechaHoraActual().Hour;
        var puntos = PuntosBase;

        if(horaActual >= HoraInicio && horaActual < HoraFin)
        {
            puntos = (int)Math.Round(PuntosBase * Multiplicador);
        }

        return puntos;
    }
}
