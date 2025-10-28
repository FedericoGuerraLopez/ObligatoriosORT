using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class PuntuacionServicio(
    IRepoPuntuacion repoPuntuacion,
    IUsuarioServicio usuarioServicio,
    IFechaHoraServicio relojObject) : IPuntuacionServicio
{
    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategiaNueva)
    {
        ArgumentNullException.ThrowIfNull(estrategiaNueva);
        repoPuntuacion.CambiarEstrategiaActiva(estrategiaNueva);
    }

    public EstrategiaPuntuacion ObtenerEstrategiaActiva()
    {
        EstrategiaPuntuacion? estrategia = repoPuntuacion.ObtenerEstrategiaActiva();
        if(estrategia == null)
        {
            throw new InvalidOperationException("No existe el estrategia Activa");
        }

        return estrategia;
    }

    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario)
    {
        EstrategiaPuntuacion? estrategia = repoPuntuacion.ObtenerEstrategiaActiva();
        if(estrategia == null)
        {
            throw new InvalidOperationException("No existe el estrategia Activa");
        }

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
        if (puntos == 0)
        {
            throw new ArgumentException("Los puntos del evento no pueden ser 0");
        }

        var saldoActual = repoPuntuacion.ObtenerSaldo(usuarioId);
        var saldoNuevo = saldoActual + puntos;
        if (saldoNuevo < 0)
        {
            throw new InvalidOperationException("Saldo insuficiente");
        }
    }
}
