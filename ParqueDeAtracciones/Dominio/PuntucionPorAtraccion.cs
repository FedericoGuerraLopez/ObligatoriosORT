namespace Dominio;

public class PuntucionPorAtraccion : IEstrategiaPuntuacion
{
    public string Nombre { get; }
    public PuntucionPorAtraccion()
    {
        Nombre = "PorAtraccion";
    }

    public int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        throw new NotImplementedException();
    }
}
