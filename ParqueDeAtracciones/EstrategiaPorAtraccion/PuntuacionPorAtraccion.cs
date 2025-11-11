using Dominio;

namespace EstrategiaPorAtraccion;

public class PuntuacionPorAtraccion : EstrategiaPuntuacion
{
    private static readonly Dictionary<string, int> PuntosPorTipo = new()
    {
        { "Montaña rusa", 100 }, { "Simulador", 80 }, { "Espectaculo", 60 }, { "Zona interactiva", 40 }
    };

    public override string Nombre => "PorAtraccion";

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        ArgumentNullException.ThrowIfNull(atraccion);

        return PuntosPorTipo.TryGetValue(atraccion.Tipo, out var puntos) ? puntos : 0;
    }
}
