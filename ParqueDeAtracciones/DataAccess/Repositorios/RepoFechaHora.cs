using DataAccess.Repositorios.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoFechaHora(ContextoSQL db) : IRepoFechaHora
{
    public DateTime? ObtenerFechaHoraConfigurada()
    {
        var configuracion = db.FechasHoraConfiguradas
            .AsNoTracking()
            .FirstOrDefault(x => x.Id == 1);

        if (configuracion == null)
        {
            return null;
        }

        // Calcular el tiempo transcurrido desde que se configuró
        TimeSpan tiempoTranscurrido = DateTime.UtcNow - configuracion.ActualizadoEn;

        // Sumar el tiempo transcurrido a la fecha configurada
        return configuracion.FechaHora.Add(tiempoTranscurrido);
    }

    public void EstablecerConfigurada(DateTime esperado)
    {
        FechaHoraConfigurada? fila = db.FechasHoraConfiguradas.FirstOrDefault(x => x.Id == 1);

        if(fila is null)
        {
            db.FechasHoraConfiguradas.Add(new FechaHoraConfigurada
            {
                Id = 1,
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
