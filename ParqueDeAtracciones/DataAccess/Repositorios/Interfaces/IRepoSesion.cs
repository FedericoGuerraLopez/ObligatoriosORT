using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoSesion
{
    public void Crear(Sesion s);
    public Sesion ObtenerPorToken(Guid token);
    public void Eliminar(Sesion ses);
}
