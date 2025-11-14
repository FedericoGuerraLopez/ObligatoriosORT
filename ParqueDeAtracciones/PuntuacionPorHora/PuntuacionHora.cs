using Dominio;

namespace EstrategiaPorAtraccion;

public class PuntuacionHora : EstrategiaPuntuacion
{
    public override string Nombre => "PorHora";

    public int HoraInicio { get; set; } = 18;
    public int HoraFin { get; set; } = 21;
    public int PuntosBase { get; set; } = 50;
    public double Multiplicador { get; set; } = 2.0;

    public PuntuacionHora()
    {
        Id = Guid.NewGuid();
    }

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(atraccion);
        ArgumentNullException.ThrowIfNull(usuario);

        var horaActual = DateTime.Now.Hour;
        var puntos = PuntosBase;

        if (horaActual >= HoraInicio && horaActual < HoraFin)
        {
            puntos = (int)Math.Round(PuntosBase * Multiplicador);
        }

        return puntos;
    }
}
