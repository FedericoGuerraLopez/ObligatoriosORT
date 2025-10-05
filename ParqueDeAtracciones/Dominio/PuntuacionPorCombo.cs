namespace Dominio;

public class PuntuacionPorCombo : EstrategiaPuntuacion
{
    public override string Nombre => "PorCombo";
    public override int CalcularPuntuacion(Atraccion atraccion, Usuario usuario)
    {
        throw new NotImplementedException();
    }

    public PuntuacionPorCombo(int puntosBonificacion = 120, int ventanaMinutos = 15, List<Atraccion>? atracciones = null)
    {
        PuntosBonificacion = puntosBonificacion;
        Atracciones = atracciones ?? new List<Atraccion>();
        VentanaMinutos = ventanaMinutos;
    }

    public PuntuacionPorCombo()
    {
    }

    public int PuntosBonificacion { get; private set; } = 120;
    public List<Atraccion> Atracciones { get; private set; } = new List<Atraccion>();

    public int VentanaMinutos { get; private set; } = 15;
}
