namespace Dominio;

public class PuntuacionPorEvento : EstrategiaPuntuacion
{
    public override string Nombre => "PorEvento";
    public int PuntosBase { get; private set; }
    public double Multiplicador { get; private set; }
    public PuntuacionPorEvento(int puntosBase = 50, double multiplicador = 2.0)
    {
        PuntosBase = puntosBase;
        Multiplicador = multiplicador;
    }

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        throw new NotImplementedException();
    }

    public bool EsParteDeEvento(Usuario usuario, Atraccion atraccion, DateTime fecha)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(atraccion);

        return false;
    }
}
