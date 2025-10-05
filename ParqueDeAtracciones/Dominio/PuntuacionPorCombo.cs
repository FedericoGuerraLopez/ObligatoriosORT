namespace Dominio;

public class PuntuacionPorCombo : EstrategiaPuntuacion
{
    public override string Nombre => "PorCombo";
    private int _puntosBonificacion = 120;
    private int _ventanaMinutos = 15;
    private List<Atraccion>? _atracciones = new List<Atraccion>();
    public override int CalcularPuntuacion(Atraccion atraccion, Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(atraccion);

        List<Visita> visitasUsuario = new List<Visita>();

        return 0;
    }

    public PuntuacionPorCombo(int puntosBonificacion = 120, int ventanaMinutos = 15, List<Atraccion>? atracciones = null)
    {
        PuntosBonificacion = puntosBonificacion;
        Atracciones = atracciones;
        VentanaMinutos = ventanaMinutos;
    }

    public PuntuacionPorCombo()
    {
    }

    public int PuntosBonificacion
    {
        get => _puntosBonificacion;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Los puntos de bonificacion deben ser mayor a 0");
            }

            _puntosBonificacion = value;
        }
    }

    public List<Atraccion>? Atracciones
    {
        get => _atracciones;
        set
        {
            if (value == null || value.Count == 0)
            {
                throw new ArgumentException("Debe haber alguna atracción necesaria");
            }

            _atracciones = value;
        }
    }

    public int VentanaMinutos
    {
        get => _ventanaMinutos;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("La ventana de minutos debe ser mayor a 0");
            }

            _ventanaMinutos = value;
        }
    }
}
