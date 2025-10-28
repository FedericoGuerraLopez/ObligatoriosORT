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
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El usuarioId no puede ser vacío.");
            }

            _usuarioId = value;
        }
    }

    public Guid RecompensaId
    {
        get => _recompensaId;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El recompensaId no puede ser vacío.");
            }

            _recompensaId = value;
        }
    }

    public DateTime Fecha
    {
        get => _fecha;
        set => _fecha = value;
    }

    public int PuntosDebitados
    {
        get => _puntosDebitados;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Los puntos debitados deben ser mayores a 0.");
            }

            _puntosDebitados = value;
        }
    }
}
