using System.Data.Entity;
using DataAccess.Repositorios.Interfaces;

namespace DataAccess.Repositorios;

public class RepoFechaHora : IRepoFechaHora
{
    private readonly ContextoSQL _db;

    public RepoFechaHora(ContextoSQL db)
    {
        _db = db;
    }

    public DateTime? ObtenerFechaHoraConfigurada()
    {
        return _db.FechasHoraConfiguradas
            .AsNoTracking()
            .FirstOrDefault(x => x.Id == 1)
            ?.FechaHora;
    }

    public void EstablecerConfigurada(DateTime esperado)
    {
        throw new NotImplementedException();
    }
}
