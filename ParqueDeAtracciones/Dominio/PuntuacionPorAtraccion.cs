namespace Dominio;

public class PuntuacionPorAtraccion : IEstrategiaPuntuacion
{
    public string Nombre { get; }
    public PuntuacionPorAtraccion()
    {
        Nombre = "PorAtraccion";
    }

    public int CalcularPuntuacion(Atraccion atraccion, Usuario ususario)
    {
        throw new NotImplementedException();
    }
}
