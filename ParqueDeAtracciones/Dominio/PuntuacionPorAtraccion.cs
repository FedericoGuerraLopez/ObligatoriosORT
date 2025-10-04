namespace Dominio;

public class PuntuacionPorAtraccion : EstrategiaPuntuacion
{
    public override string Nombre => "PorAtraccion";

    private static readonly Dictionary<string, int> PuntosPorTipo = new()
    {
        { "Montaña Rusa", 100 },
        { "Simulador", 80 },
        { "Espectaculo", 60 },
        { "Zona interactiva", 40 }
    };

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        ArgumentNullException.ThrowIfNull(atraccion);

        if (PuntosPorTipo.TryGetValue(atraccion.Tipo, out var puntos))
        {
            return puntos;
        }

        return 0;
    }
}
