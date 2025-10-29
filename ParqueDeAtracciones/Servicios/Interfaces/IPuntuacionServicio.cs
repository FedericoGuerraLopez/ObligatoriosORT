using Dominio;

namespace Servicios.Interfaces;

public interface IPuntuacionServicio
{
    public void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategiaNueva);
    public EstrategiaPuntuacion ObtenerEstrategiaActiva();
    public int OtorgarPuntos(Atraccion atraccion, Usuario usuario);

    public int ObtenerSaldo(Guid idUsuario);

    public List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta);

    public void RegistrarEvento(Guid usuarioId, string origen, string? detalle, int puntos, string estrategiaNombre);
}
