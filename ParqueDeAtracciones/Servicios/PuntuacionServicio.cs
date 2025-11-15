using System.Text.Json;
using DataAccess;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using EstrategiaPorAtraccion;
using Servicios.Interfaces;

namespace Servicios;

public class PuntuacionServicio : IPuntuacionServicio
{
    private readonly IRepoPuntuacion _repoPuntuacion;
    private readonly IUsuarioServicio _usuarioServicio;
    private readonly IFechaHoraServicio _reloj;
    private readonly IEstrategiaLogic _estrategiaLogic;
    private readonly IAtraccionServicio _atraccionServicio;

    // Cache en memoria de la estrategia activa
    private EstrategiaPuntuacion? _estrategiaActiva;

    public PuntuacionServicio(
        IRepoPuntuacion repoPuntuacion,
        IUsuarioServicio usuarioServicio,
        IFechaHoraServicio reloj,
        IEstrategiaLogic estrategiaLogic,
        IAtraccionServicio atraccionServicio)
    {
        _repoPuntuacion = repoPuntuacion;
        _usuarioServicio = usuarioServicio;
        _reloj = reloj;
        _estrategiaLogic = estrategiaLogic;
        _atraccionServicio = atraccionServicio;
    }

    // ========================================
    // MÉTODOS DE ESTRATEGIA (MODIFICADOS)
    // ========================================

    public EstrategiaPuntuacion ObtenerEstrategiaActiva()
    {
        // Si ya está en cache, devolverla
        if (_estrategiaActiva != null)
        {
            return _estrategiaActiva;
        }

        // Cargar desde BD
        var config = _repoPuntuacion.ObtenerConfigEstrategiaActiva();

        if (config == null)
        {
            // Primera vez: usar estrategia por defecto
            _estrategiaActiva = new PuntuacionPorAtraccion();
            _estrategiaActiva.ConfigurarProveedorFecha(_reloj.ObtenerAhora);
            return _estrategiaActiva;
        }

        // Reconstruir la estrategia según el tipo
        _estrategiaActiva = config.TipoEstrategia switch
        {
            "Plugin" => CargarEstrategiaPlugin(config.IdentificadorEstrategia),
            "PorCombo" => CargarEstrategiaPorCombo(config.ConfiguracionJson),
            "PorAtraccion" => new PuntuacionPorAtraccion(),
            "PorEvento" => new PuntuacionPorEvento(),
            _ => new PuntuacionPorAtraccion()
        };

        _estrategiaActiva.ConfigurarProveedorFecha(_reloj.ObtenerAhora);
        return _estrategiaActiva;
    }

    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategiaNueva)
    {
        ArgumentNullException.ThrowIfNull(estrategiaNueva);

        // Configurar proveedor de fecha
        estrategiaNueva.ConfigurarProveedorFecha(_reloj.ObtenerAhora);

        // Determinar tipo y crear configuración
        var config = new EstrategiaActivaConfig
        {
            ActualizadoEn = DateTime.Now
        };

        // Identificar el tipo de estrategia
        var tipoEstrategia = estrategiaNueva.GetType().Name;

        if (estrategiaNueva is PuntuacionPorCombo combo)
        {
            config.TipoEstrategia = "PorCombo";
            config.IdentificadorEstrategia = "PorCombo";
            config.ConfiguracionJson = JsonSerializer.Serialize(new
            {
                PuntosBonificacion = combo.PuntosBonificacion,
                VentanaMinutos = combo.VentanaMinutos
            });
        }
        else if (tipoEstrategia == "PuntuacionPorAtraccion")
        {
            config.TipoEstrategia = "PorAtraccion";
            config.IdentificadorEstrategia = "PorAtraccion";
        }
        else if (tipoEstrategia == "PuntuacionPorEvento")
        {
            config.TipoEstrategia = "PorEvento";
            config.IdentificadorEstrategia = "PorEvento";
        }
        else if (estrategiaNueva.GetType().Assembly != typeof(EstrategiaPuntuacion).Assembly)
        {
            // Es un plugin (viene de otro ensamblado)
            config.TipoEstrategia = "Plugin";
            config.IdentificadorEstrategia = estrategiaNueva.GetType().FullName!;
        }
        else
        {
            throw new InvalidOperationException($"Tipo de estrategia no reconocido: {tipoEstrategia}");
        }

        // Persistir configuración
        _repoPuntuacion.GuardarConfigEstrategiaActiva(config);

        // Actualizar cache
        _estrategiaActiva = estrategiaNueva;
    }

    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario)
    {
        var estrategia = ObtenerEstrategiaActiva();
        return estrategia.CalcularPuntuacion(atraccion, usuario);
    }

    // ========================================
    // MÉTODOS EXISTENTES (SIN CAMBIOS)
    // ========================================

    public int ObtenerSaldo(Guid idUsuario)
    {
        _usuarioServicio.ObtenerUsuarioPorID(idUsuario);
        return _repoPuntuacion.ObtenerSaldo(idUsuario);
    }

    public List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta)
    {
        _usuarioServicio.ObtenerUsuarioPorID(usuarioId);
        return _repoPuntuacion.ObtenerHistorial(usuarioId, desde, hasta);
    }

    public void RegistrarEvento(Guid usuarioId, string origen, string detalle, int puntos, string estrategiaNombre)
    {
        _usuarioServicio.ObtenerUsuarioPorID(usuarioId);
        if(puntos == 0)
        {
            throw new ArgumentException("Los puntos del evento no pueden ser 0");
        }

        var saldoActual = _repoPuntuacion.ObtenerSaldo(usuarioId);
        var saldoNuevo = saldoActual + puntos;
        if(saldoNuevo < 0)
        {
            throw new InvalidOperationException("Saldo insuficiente");
        }

        var item = new PuntuacionHistorial
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            FechaHora = _reloj.ObtenerAhora(),
            Origen = origen ?? string.Empty,
            Detalle = detalle ?? string.Empty,
            Puntos = puntos,
            EstrategiaNombre = estrategiaNombre ?? string.Empty
        };
        _repoPuntuacion.AgregarMovimiento(item);
        _repoPuntuacion.ActualizarSaldo(usuarioId, saldoNuevo);
        _repoPuntuacion.GuardarCambios();
    }

    // ========================================
    // MÉTODOS PRIVADOS (NUEVOS)
    // ========================================

    private EstrategiaPuntuacion CargarEstrategiaPlugin(string typeFullName)
    {
        var estrategias = _estrategiaLogic.GetAllEstrategias();
        var estrategia = estrategias.FirstOrDefault(e => e.GetType().FullName == typeFullName);

        if (estrategia == null)
        {
            throw new InvalidOperationException(
                $"No se pudo cargar el plugin '{typeFullName}'. " +
                "Asegúrate de que el DLL esté en la carpeta Plugins.");
        }

        return estrategia;
    }

    private EstrategiaPuntuacion CargarEstrategiaPorCombo(string? json)
    {
        if (string.IsNullOrEmpty(json))
        {
            throw new InvalidOperationException("Configuración de PorCombo no encontrada.");
        }

        var config = JsonSerializer.Deserialize<ComboConfig>(json);
        if (config == null)
        {
            throw new InvalidOperationException("Configuración de PorCombo inválida.");
        }

        var atracciones = config.AtraccionesIds
            .Select(_atraccionServicio.ObtenerAtraccion)
            .Where(a => a != null)
            .ToList()!;

        return new PuntuacionPorCombo(
            config.PuntosBonificacion,
            config.VentanaMinutos,
            atracciones);
    }

    // Clase auxiliar para deserializar configuración de Combo
    private class ComboConfig
    {
        public int PuntosBonificacion { get; set; }
        public int VentanaMinutos { get; set; }
        public List<Guid> AtraccionesIds { get; set; } = new();
    }
}
