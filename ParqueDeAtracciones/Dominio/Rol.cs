namespace Dominio;

public abstract class Rol
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Nombre { get; protected init; }
    protected Rol(string nombre) => Nombre = nombre;
}
