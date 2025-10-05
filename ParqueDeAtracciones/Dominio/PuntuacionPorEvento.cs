namespace Dominio;

public class PuntuacionPorEvento : EstrategiaPuntuacion
{
    public PuntuacionPorEvento(int puntosBase = 50, double multiplicador = 2.0)
    {
        PuntosBase = puntosBase;
        Multiplicador = multiplicador;
    }

    public PuntuacionPorEvento()
    {
    }

    public override string Nombre => "PorEvento";
    public int PuntosBase { get; private set; } = 50;
    public double Multiplicador { get; private set; } = 2.0;

    public override int CalcularPuntuacion(Atraccion atraccion, Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(atraccion);

        var puntosRetornar = PuntosBase;
        if(CorrespondeBonificacion(usuario, atraccion))
        {
            puntosRetornar = (int)Math.Round(PuntosBase * Multiplicador);
        }

        return puntosRetornar;
    }

    public bool CorrespondeBonificacion(Usuario usuario, Atraccion atraccion)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        ArgumentNullException.ThrowIfNull(atraccion);

        if(!usuario.Tickets.Any())
        {
            return false;
        }

        var hoy = DateTime.Today;

        foreach (var ticket in usuario.Tickets)
        {
            if (ticket.Tipo != "Evento Especial")
            {
                continue;
            }

            if (ticket.FechaDeVisita.Date != hoy)
            {
                continue;
            }

            var evento = ticket.EventoTematico;

            if (evento!.Atracciones.Any(a => a.Id == atraccion.Id))
            {
                return true;
            }
        }

        return false;
    }
}
