using System.Text.Json;
using DataAccess;
using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class PuntuacionServicio(
    IRepoPuntuacion repoPuntuacion,
    IUsuarioServicio usuarioServicio,
    IFechaHoraServicio reloj,
    IEstrategiaLogic estrategiaLogic,
    IAtraccionServicio atraccionServicio)
    : IPuntuacionServicio
{
    private EstrategiaPuntuacion? _estrategiaActiva;

    public EstrategiaPuntuacion ObtenerEstrategiaActiva()
    {
        if(_estrategiaActiva != null)
        {
            return _estrategiaActiva;
        }

        var config = repoPuntuacion.ObtenerConfigEstrategiaActiva();

        if(config == null)
        {
            _estrategiaActiva = new PuntuacionPorAtraccion();
            _estrategiaActiva.ConfigurarProveedorFecha(reloj.ObtenerAhora);
            return _estrategiaActiva;
        }

        _estrategiaActiva = config.TipoEstrategia switch
        {
            "Plugin" => CargarEstrategiaPlugin(config.IdentificadorEstrategia),
            "PorCombo" => CargarEstrategiaPorCombo(config.ConfiguracionJson),
            "PorAtraccion" => new PuntuacionPorAtraccion(),
            "PorEvento" => new PuntuacionPorEvento(),
            _ => new PuntuacionPorAtraccion()
        };

        _estrategiaActiva.ConfigurarProveedorFecha(reloj.ObtenerAhora);
        return _estrategiaActiva;
    }

    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategiaNueva)
    {
        ArgumentNullException.ThrowIfNull(estrategiaNueva);

        estrategiaNueva.ConfigurarProveedorFecha(reloj.ObtenerAhora);

        var config = new EstrategiaActivaConfig { ActualizadoEn = DateTime.Now };

        var tipoEstrategia = estrategiaNueva.GetType().Name;

        if(estrategiaNueva is PuntuacionPorCombo combo)
        {
            config.TipoEstrategia = "PorCombo";
            config.IdentificadorEstrategia = "PorCombo";
            config.ConfiguracionJson = JsonSerializer.Serialize(new
            {
                PuntosBonificacion = combo.PuntosBonificacion,
                VentanaMinutos = combo.VentanaMinutos,
                AtraccionesIds = combo.Atracciones?.Select(a => a.Id).ToList() ?? []
            });
        }
        else if(tipoEstrategia == "PuntuacionPorAtraccion")
        {
            config.TipoEstrategia = "PorAtraccion";
            config.IdentificadorEstrategia = "PorAtraccion";
        }
        else if(tipoEstrategia == "PuntuacionPorEvento")
        {
            config.TipoEstrategia = "PorEvento";
            config.IdentificadorEstrategia = "PorEvento";
        }
        else if(estrategiaNueva.GetType().Assembly != typeof(EstrategiaPuntuacion).Assembly)
        {
            config.TipoEstrategia = "Plugin";
            config.IdentificadorEstrategia = estrategiaNueva.GetType().FullName!;
        }
        else
        {
            throw new InvalidOperationException($"Tipo de estrategia no reconocido: {tipoEstrategia}");
        }

        repoPuntuacion.GuardarConfigEstrategiaActiva(config);

        _estrategiaActiva = estrategiaNueva;
    }

    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario)
    {
        var estrategia = ObtenerEstrategiaActiva();
        return estrategia.CalcularPuntuacion(atraccion, usuario);
    }

    public int ObtenerSaldo(Guid idUsuario)
    {
        usuarioServicio.ObtenerUsuarioPorID(idUsuario);
        return repoPuntuacion.ObtenerSaldo(idUsuario);
    }

    public List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta)
    {
        usuarioServicio.ObtenerUsuarioPorID(usuarioId);
        return repoPuntuacion.ObtenerHistorial(usuarioId, desde, hasta);
    }

    public void RegistrarEvento(Guid usuarioId, string origen, string detalle, int puntos, string estrategiaNombre)
    {
        usuarioServicio.ObtenerUsuarioPorID(usuarioId);
        if(puntos == 0)
        {
            throw new ArgumentException("Los puntos del evento no pueden ser 0");
        }

        var saldoActual = repoPuntuacion.ObtenerSaldo(usuarioId);
        var saldoNuevo = saldoActual + puntos;
        if(saldoNuevo < 0)
        {
            throw new InvalidOperationException("Saldo insuficiente");
        }

        var item = new PuntuacionHistorial
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            FechaHora = reloj.ObtenerAhora(),
            Origen = origen ?? string.Empty,
            Detalle = detalle ?? string.Empty,
            Puntos = puntos,
            EstrategiaNombre = estrategiaNombre ?? string.Empty
        };
        repoPuntuacion.AgregarMovimiento(item);
        repoPuntuacion.ActualizarSaldo(usuarioId, saldoNuevo);
        repoPuntuacion.GuardarCambios();
    }

    private EstrategiaPuntuacion CargarEstrategiaPlugin(string typeFullName)
    {
        var estrategias = estrategiaLogic.GetAllEstrategias();
        var estrategia = estrategias.FirstOrDefault(e => e.GetType().FullName == typeFullName);

        if(estrategia == null)
        {
            throw new InvalidOperationException(
                $"No se pudo cargar el plugin '{typeFullName}'. " +
                "Asegúrate de que el DLL esté en la carpeta Plugins.");
        }

        return estrategia;
    }

    private EstrategiaPuntuacion CargarEstrategiaPorCombo(string? json)
    {
        if(string.IsNullOrEmpty(json))
        {
            throw new InvalidOperationException("Configuración de PorCombo no encontrada.");
        }

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        if(!root.TryGetProperty("PuntosBonificacion", out var puntosBonificacionElement) ||
           !root.TryGetProperty("VentanaMinutos", out var ventanaMinutosElement) ||
           !root.TryGetProperty("AtraccionesIds", out var atraccionesIdsElement))
        {
            throw new InvalidOperationException("Configuración de PorCombo inválida.");
        }

        var puntosBonificacion = puntosBonificacionElement.GetInt32();
        var ventanaMinutos = ventanaMinutosElement.GetInt32();
        var atraccionesIds = atraccionesIdsElement.EnumerateArray()
            .Select(e => e.GetGuid())
            .ToList();

        if(atraccionesIds.Count == 0)
        {
            throw new InvalidOperationException("La configuración de PorCombo debe incluir al menos una atracción.");
        }

        var atracciones = atraccionesIds
            .Select(id =>
            {
                try
                {
                    return atraccionServicio.ObtenerAtraccion(id);
                }
                catch
                {
                    return null;
                }
            })
            .Where(a => a != null)
            .Cast<Atraccion>()
            .ToList();

        if(atracciones.Count == 0)
        {
            throw new InvalidOperationException(
                "No se pudieron cargar las atracciones del combo. " +
                "Verifica que las atracciones configuradas existan en la base de datos.");
        }

        return new PuntuacionPorCombo(
            puntosBonificacion,
            ventanaMinutos,
            atracciones);
    }
}
