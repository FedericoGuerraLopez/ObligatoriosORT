namespace Dominio;

public class PuntuacionPorEvento : EstrategiaPuntuacion
{
    private readonly int _puntosBase = 50;
    private readonly double _multiplicador = 2.0;
    public PuntuacionPorEvento(int puntosBase = 50, double multiplicador = 2.0)
    {
        _puntosBase = puntosBase;
        _multiplicador = multiplicador;
    }

    public PuntuacionPorEvento()
    {
    }

    public override string Nombre => "PorEvento";
    public int PuntosBase => _puntosBase;
    public double Multiplicador => _multiplicador;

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

        DateTime hoy = ObtenerFechaHoraActual().Date;

        foreach(Ticket? ticket in usuario.Tickets)
        {
            if(ticket.TipoEntrada != "Evento Especial")
            {
                continue;
            }

            if(ticket.FechaDeVisita.Date != hoy)
            {
                continue;
            }

            EventoTematico? evento = ticket.EventoTematico;

            if(evento!.Atracciones.Any(a => a.Id == atraccion.Id))
            {
                return true;
            }
        }

        return false;
    }
}
