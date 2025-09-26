using System.Globalization;
using DataAccess.Repositorios.Interfaces;
using Servicios.Interfaces;

namespace Servicios;

public class FechaHoraServicio(IRepoFechaHora repo, Func<DateTime> reloj) : IFechaHoraServicio
{
    public bool LaHoraEsConfigurada()
    {
        return repo.ObtenerFechaHoraConfigurada().HasValue;
    }

    public DateTime ObtenerAhora()
    {
        return repo.ObtenerFechaHoraConfigurada() ?? reloj();
    }

    public void ConfigurarFechaHora(string fechaHoraTexto)
    {
        if(string.IsNullOrWhiteSpace(fechaHoraTexto))
        {
            throw new ArgumentException("La fecha/hora no puede ser vacía.", nameof(fechaHoraTexto));
        }

        const string formato = "yyyy-MM-ddTHH:mm";
        DateTime fechaHora = DateTime.ParseExact(
            fechaHoraTexto,
            formato,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);

        repo.EstablecerConfigurada(fechaHora);
    }
}
