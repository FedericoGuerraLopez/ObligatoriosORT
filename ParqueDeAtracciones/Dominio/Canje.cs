namespace Dominio;

public class Canje
{
    private Guid? _id;
    private Guid _usuarioId;
    private Guid _recompensaId;
    private DateTime _fecha;
    private int _puntosDebitados;

    public Canje()
    {
        Id = Guid.NewGuid();
    }

    public Canje(Guid usuarioId, Guid recompensaId, DateTime fecha, int puntosDebitados)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        RecompensaId = recompensaId;
        Fecha = fecha;
        PuntosDebitados = puntosDebitados;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set => _id = value;
    }

    public Guid UsuarioId
    {
        get => _usuarioId;
        set
        {
            _usuarioId = value;
        }
    }

    public Guid RecompensaId
    {
        get => _recompensaId;
        set
        {
            _recompensaId = value;
        }
    }

    public DateTime Fecha
    {
        get => _fecha;
        set => _fecha = value; // si querés, podés exigir value > DateTime.MinValue
    }

    public int PuntosDebitados
    {
        get => _puntosDebitados;
        set
        {
            _puntosDebitados = value;
        }
    }
}
