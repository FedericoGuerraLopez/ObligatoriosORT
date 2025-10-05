namespace Dominio;

public class PuntuacionPorCombo : EstrategiaPuntuacion
{
    public override string Nombre => "PorCombo";
    private int _puntosBonificacion = 120;
    private int _ventanaMinutos = 15;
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

    public int PuntosBonificacion
    {
        get => _puntosBonificacion;
        set => _puntosBonificacion = value;
    }

    public List<Atraccion> Atracciones { get; private set; } = new List<Atraccion>();
    public int VentanaMinutos
    {
        get => _ventanaMinutos;
        set
        {
            if (value == 0)
            {
                throw new ArgumentException("La ventana de minutos debe ser mayor a 0");
            }

            _ventanaMinutos = value;
        }
    }
}
