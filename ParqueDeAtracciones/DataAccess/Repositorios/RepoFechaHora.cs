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
       throw new NotImplementedException();
    }

    public void EstablecerConfigurada(DateTime esperado)
    {
        throw new NotImplementedException();
    }
}
