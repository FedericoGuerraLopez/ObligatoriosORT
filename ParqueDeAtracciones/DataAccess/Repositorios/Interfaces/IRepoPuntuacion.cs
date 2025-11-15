using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoPuntuacion
{
    EstrategiaPuntuacion? ObtenerEstrategiaActiva();
    void CambiarEstrategiaActiva(EstrategiaPuntuacion estrategia);

    int ObtenerSaldo(Guid idUsuario);

    List<PuntuacionHistorial> ObtenerHistorial(Guid usuarioId, DateTime? desde, DateTime? hasta);
    void AgregarMovimiento(PuntuacionHistorial item);
    void ActualizarSaldo(Guid usuarioId, int nuevoTotal);
    void GuardarCambios();

    EstrategiaActivaConfig? ObtenerConfigEstrategiaActiva();
    void GuardarConfigEstrategiaActiva(EstrategiaActivaConfig config);
}
