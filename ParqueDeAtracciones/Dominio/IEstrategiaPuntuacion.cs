namespace Dominio;

public interface IEstrategiaPuntuacion
{
    public string Nombre => "PorAtraccion";
    int CalcularPuntuacion(Atraccion atraccion, Usuario ususario );
}
