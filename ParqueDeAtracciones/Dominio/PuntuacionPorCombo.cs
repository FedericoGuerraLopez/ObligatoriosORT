namespace Dominio;

public class PuntuacionPorCombo : EstrategiaPuntuacion
{
    private List<Atraccion>? _atracciones = [];
    private int _puntosBonificacion = 120;
    private int _ventanaMinutos = 15;

    public PuntuacionPorCombo(int puntosBonificacion = 120, int ventanaMinutos = 15,
        List<Atraccion>? atracciones = null)
    {
        PuntosBonificacion = puntosBonificacion;
        Atracciones = atracciones;
        VentanaMinutos = ventanaMinutos;
    }

    public PuntuacionPorCombo()
    {
    }

    public override string Nombre => "PorCombo";

    public int PuntosBonificacion
    {
        get => _puntosBonificacion;
        private set
        {
            if(value <= 0)
            {
                throw new ArgumentException("Los puntos de bonificacion deben ser mayor a 0");
            }

            _puntosBonificacion = value;
        }
    }

    public List<Atraccion>? Atracciones
    {
        get => _atracciones;
        private set
        {
            if(value == null || value.Count == 0)
            {
                throw new ArgumentException("Debe haber alguna atracción necesaria");
            }

            _atracciones = value;
        }
    }

    public int VentanaMinutos
    {
        get => _ventanaMinutos;
        private set
        {
            if(value <= 0)
            {
                throw new ArgumentException("La ventana de minutos debe ser mayor a 0");
            }

            _ventanaMinutos = value;
        }
    }

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(atraccion);

        if(!Atracciones!.Any(a => a.Id == atraccion.Id))
        {
            return 0;
        }

        RolVisitante? visitante = usuario.Roles.OfType<RolVisitante>().FirstOrDefault();

        if(visitante == null)
        {
            throw new ArgumentException("El usuario debe ser visitante");
        }

        DateTime ahora = DateTime.Now;
        DateTime ventanaInicio = ahora.AddMinutes(-VentanaMinutos);

        var visitasRecientes = visitante.Visita!
            .Where(v => v.FechaVisita >= ventanaInicio && v.FechaVisita <= ahora)
            .ToList();

        var atraccionesDelComboVisitadas = Atracciones!
            .Where(a => a.Id != atraccion.Id)
            .Count(a => visitasRecientes.Any(v => v.AtraccionId == a.Id));

        if(atraccionesDelComboVisitadas == Atracciones!.Count - 1)
        {
            return PuntosBonificacion;
        }

        return 0;
    }
}
