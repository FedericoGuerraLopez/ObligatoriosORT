namespace Dominio;

public class PuntuacionPorEvento : IEstrategiaPuntuacion
{
    public string Nombre { get; }
    public int PuntosBase { get; }
    public double Multiplicador { get; }
    public PuntuacionPorEvento(int puntosBase = 50, double multiplicador = 2.0)
    {
        Nombre = "PorEvento";
        PuntosBase = 50;
        Multiplicador = 2.0;
    }

    public int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        throw new NotImplementedException();
    }
}
