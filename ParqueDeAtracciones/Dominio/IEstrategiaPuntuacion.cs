namespace Dominio;

public interface IEstrategiaPuntuacion
{
    string Nombre { get; }
    int CalcularPuntuacion();
}
