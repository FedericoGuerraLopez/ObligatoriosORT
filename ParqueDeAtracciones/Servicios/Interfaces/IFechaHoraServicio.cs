namespace Servicios.Interfaces;

public interface IFechaHoraServicio
{
    public bool EsConfigurada();
    public DateTime ObtenerAhora();
}
