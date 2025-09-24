namespace Dominio;

public class Usuario
{
    public Guid Nfc { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Correo { get; set; }
    public string? Contrasena { get; set; }

    public Usuario(Guid nfc, string nombre, string apellido, string? correo, string? contrasena)
    {
        Nfc = nfc;
        Nombre = nombre;
        Apellido = apellido;
        Correo = correo;
        Contrasena = contrasena;
    }
}
