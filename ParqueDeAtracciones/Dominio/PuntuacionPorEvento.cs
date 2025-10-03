namespace Dominio;

public class PuntuacionPorEvento : IEstrategiaPuntuacion
{
    public string Nombre { get; }
    public int PuntosBase { get; }
    public double Multiplicador { get; }
    public PuntuacionPorEvento(int puntosBase = 50, double multiplicador = 2.0)
    {
        Nombre = "PorEvento";
        PuntosBase = puntosBase;
        Multiplicador = multiplicador;
    }

    public int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        throw new NotImplementedException();
    }

    public bool EsParteDeEvento(Usuario ususario, Atraccion atraccion, DateTime fecha)
    {
        ArgumentNullException.ThrowIfNull(ususario);
        ArgumentNullException.ThrowIfNull(atraccion);

        return false;
    }
}
