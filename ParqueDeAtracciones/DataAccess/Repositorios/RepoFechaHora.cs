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
        var fila = _db.FechasHoraConfiguradas.FirstOrDefault(x => x.Id == 1);

        if (fila is null)
        {
            _db.FechasHoraConfiguradas.Add(new FechaHoraConfigurada
            {
                Id = 1,                        // fila única
                FechaHora = esperado,
                ActualizadoEn = DateTime.UtcNow
            });
        }
        else
        {
            fila.FechaHora = esperado;
            fila.ActualizadoEn = DateTime.UtcNow;
        }

        _db.SaveChanges();
    }
}
