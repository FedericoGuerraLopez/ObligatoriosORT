namespace Dominio;

public class PuntuacionPorAtraccion : IEstrategiaPuntuacion
{
    public string Nombre { get; }

    private static readonly Dictionary<string, int> PuntosPorTipo = new()
    {
        { "Montaña Rusa", 100 },
        { "Simulador", 80 },
        { "Espectaculo", 60 },
        { "Zona interactiva", 40 }
    };

    public PuntuacionPorAtraccion()
    {
        Nombre = "PorAtraccion";
    }

    public int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        if (PuntosPorTipo.TryGetValue(atraccion.Tipo, out var puntos))
        {
            return puntos;
        }

        return 0;
    }
}
