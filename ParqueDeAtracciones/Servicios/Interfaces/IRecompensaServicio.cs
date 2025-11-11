using Dominio;

namespace Servicios.Interfaces;

public interface IRecompensaServicio
{
    public Guid CrearRecompensa(Recompensa r);
    public Guid CanjearRecompensa(Guid usuarioId, Guid recompensaId);
    List<Recompensa> ObtenerRecompensas();
}
