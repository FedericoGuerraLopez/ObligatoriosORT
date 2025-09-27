namespace Dominio;

public abstract class Rol(string nombre)
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Nombre { get; protected init; } = nombre;
}
