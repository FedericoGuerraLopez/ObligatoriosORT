namespace Dominio;

public class Usuario
{
    public Guid Nfc { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Correo { get; set; }
    public string? Contrasena { get; set; }

    public Usuario(string nombre, string apellido, string? correo, string? contrasena)
    {
        Nfc = Guid.NewGuid();
        Nombre = nombre;
        Apellido = apellido;
        Correo = correo;
        Contrasena = contrasena;
    }
}
