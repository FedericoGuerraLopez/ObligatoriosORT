using Dominio;

namespace DataAccess.Repositorios.Interfaces;

public interface IRepoAtraccion
{
    public Guid AgregarAtraccion(Atraccion atraccion);
    public List<Atraccion> ObtenerAtracciones();
    public void EliminarAtraccion(Guid idAtraccion);
    public Atraccion? ObtenerAtraccion(Guid idAtraccion);
    public bool NombreEnUso(string nombreEnUso);

    public bool ExisteAtraccion(Guid idAtraccion);
    public void ModificarAtraccion(Guid id, Atraccion atraccion);
    public void GuardarCambios();
}
