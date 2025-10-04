using DataAccess.Repositorios.Interfaces;
using Dominio;

namespace DataAccess;

public class RepoVisita : IRepoVisita
{
    public Guid Crear(Visita visita)
    {
        throw new NotImplementedException();
    }

    public Visita ObtenerPorId(Guid id)
    {
        throw new NotImplementedException();
    }

    public List<Visita> ObtenerPorUsuario(Guid usuarioId)
    {
        throw new NotImplementedException();
    }
}
