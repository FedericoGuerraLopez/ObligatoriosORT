namespace Servicios.Interfaces;

public interface IFechaHoraServicio
{
    public bool LaHoraEsConfigurada();
    public DateTime ObtenerAhora();

    public void ConfigurarFechaHora(string nuevaFecha);
}
