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

        fechaHoraTexto = fechaHoraTexto.Trim();

        const string formato = "yyyy-MM-dd'T'HH:mm"; // el 'T' literal entre comillas opcional pero explícito
        if (!DateTime.TryParseExact(
                fechaHoraTexto,
                formato,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AllowWhiteSpaces,
                out var fechaHora))
        {
            throw new ArgumentException(
                $"Formato inválido. Use {formato} (ej: 2025-09-02T14:45)." + fechaHoraTexto,
                nameof(fechaHoraTexto));
        }

        repo.EstablecerConfigurada(fechaHora);
    }
}
