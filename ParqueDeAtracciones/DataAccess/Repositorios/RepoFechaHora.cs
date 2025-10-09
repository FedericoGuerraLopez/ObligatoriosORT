using DataAccess.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoFechaHora(ContextoSQL db) : IRepoFechaHora
{
    public DateTime? ObtenerFechaHoraConfigurada()
    {
        return db.FechasHoraConfiguradas
            .AsNoTracking()
            .FirstOrDefault(x => x.Id == 1)
            ?.FechaHora;
    }

    public void EstablecerConfigurada(DateTime esperado)
    {
        FechaHoraConfigurada? fila = db.FechasHoraConfiguradas.FirstOrDefault(x => x.Id == 1);

        if(fila is null)
        {
            db.FechasHoraConfiguradas.Add(new FechaHoraConfigurada
            {
                Id = 1, // fila única
                FechaHora = esperado,
                ActualizadoEn = DateTime.UtcNow
            });
        }
        else
        {
            fila.FechaHora = esperado;
            fila.ActualizadoEn = DateTime.UtcNow;
        }

        db.SaveChanges();
    }
}
