using Dominio;

namespace Modelos.Request;

public class RecompensaRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int CostoPuntos { get; set; }
    public int CantidadDisponible { get; set; }
    public string? NivelMembresiaRequerido { get; set; }

    public Recompensa ToEntity()
    {
        return new Recompensa(Nombre, CostoPuntos, CantidadDisponible, Descripcion, NivelMembresiaRequerido);
    }
}
