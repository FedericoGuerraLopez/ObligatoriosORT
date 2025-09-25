namespace Modelos.Request;

public class UsuarioRequest
{
    public UsuarioRequest(string nombre)
    {
        Nombre = nombre;
    }

    public string Nombre { get; set; }
}
