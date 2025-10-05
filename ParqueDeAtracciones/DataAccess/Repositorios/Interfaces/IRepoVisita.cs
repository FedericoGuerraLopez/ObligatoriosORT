using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoVisita
{
    public Guid Crear(Visita visita);
    public Visita ObtenerPorId(Guid id);

    public List<Visita> ObtenerPorUsuario(Guid usuarioId);

    List<Visita> ObtenerEntre(DateTime desde, DateTime hasta);
}
