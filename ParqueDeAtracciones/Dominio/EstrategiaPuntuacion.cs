namespace Dominio;

public abstract class EstrategiaPuntuacion
{
    public Guid Id { get; set; }
    public abstract string Nombre { get; }
    public abstract int CalcularPuntuacion(Atraccion atraccion, Usuario ususario );

    protected EstrategiaPuntuacion()
    {
    }
}
