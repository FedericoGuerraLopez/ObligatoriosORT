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
        VentanaMinutos = ventanaMinutos;
        Atracciones = atracciones;
    }

    public PuntuacionPorCombo()
    {
    }

    public override string Nombre => "PorCombo";

    public int PuntosBonificacion
    {
        get => _puntosBonificacion;
        set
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
        set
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
        set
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

        if(Atracciones == null || Atracciones.Count == 0)
        {
            throw new InvalidOperationException("La estrategia PorCombo no tiene atracciones configuradas");
        }

        if(!Atracciones.Any(a => a.Id == atraccion.Id))
        {
            return 0;
        }

        RolVisitante? visitante = usuario.Roles.OfType<RolVisitante>().FirstOrDefault();

        if(visitante == null)
        {
            throw new ArgumentException("El usuario debe ser visitante");
        }

        DateTime ahora = ObtenerFechaHoraActual();
        DateTime ventanaInicio = ahora.AddMinutes(-VentanaMinutos);

        var visitasRecientes = usuario.Visitas
            .Where(v => v.FechaVisita >= ventanaInicio && v.FechaVisita <= ahora)
            .ToList();

        Console.WriteLine($"[PuntuacionPorCombo] Atracción actual: {atraccion.Id}");
        Console.WriteLine($"[PuntuacionPorCombo] Total visitas del usuario: {usuario.Visitas.Count}");
        Console.WriteLine($"[PuntuacionPorCombo] Visitas recientes en ventana: {visitasRecientes.Count}");
        Console.WriteLine($"[PuntuacionPorCombo] Ventana de tiempo: {ventanaInicio:yyyy-MM-dd HH:mm:ss} a {ahora:yyyy-MM-dd HH:mm:ss}");

        foreach(var v in visitasRecientes)
        {
            Console.WriteLine($"[PuntuacionPorCombo]   - Visita a atracción {v.AtraccionId} en {v.FechaVisita:yyyy-MM-dd HH:mm:ss}");
        }

        var otrasAtraccionesDelComboVisitadas = Atracciones
            .Where(a => a.Id != atraccion.Id)
            .Count(a => visitasRecientes.Any(v => v.AtraccionId == a.Id));

        var atraccionesDelComboVisitadas = otrasAtraccionesDelComboVisitadas + 1;

        if(atraccionesDelComboVisitadas == Atracciones.Count)
        {
            return PuntosBonificacion;
        }

        Console.WriteLine($"[PuntuacionPorCombo] Combo incompleto, retornando 0 puntos");
        return 0;
    }
}
