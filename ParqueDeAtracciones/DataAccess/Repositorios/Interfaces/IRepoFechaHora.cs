namespace DataAccess.Repositorios.Interfaces;

public interface IRepoFechaHora
{
    public DateTime? ObtenerFechaHoraConfigurada();
    public void EstablecerConfigurada(DateTime esperado);
}
