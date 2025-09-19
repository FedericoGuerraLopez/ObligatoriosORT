using Modelos.Request;

namespace Servicios;

public interface IAtraccionServicio
{
    public Guid AgregarAtraccion(AtraccionRequest atraccion);
}
