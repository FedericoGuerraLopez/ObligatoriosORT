namespace Dominio;

public class Visita
{
    private Guid? _id;
    private Guid? _usuarioId;
    private Guid? _atraccionId;
    private DateTime _fechaVisita;

    public Visita()
    {
        _id = Guid.NewGuid();
        _usuarioId = Guid.NewGuid();
        _atraccionId = Guid.NewGuid();
        _fechaVisita = DateTime.UtcNow;
    }

    public Visita(Guid usuarioId, Guid atraccionId, DateTime fechaVisita)
    {
        _id = Guid.NewGuid();
        UsuarioId = usuarioId;
        AtraccionId = atraccionId;
        FechaVisita = fechaVisita;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El Id no puede ser vacío.");
            }

            _id = value;
        }
    }

    public Guid UsuarioId
    {
        get => (Guid)_usuarioId!;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El UsuarioId no puede ser vacío.");
            }

            _usuarioId = value;
        }
    }

    public Guid AtraccionId
    {
        get => (Guid)_atraccionId!;
        set
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("El AtraccionId no puede ser vacío.");
            }

            _atraccionId = value;
        }
    }

    public DateTime FechaVisita
    {
        get => _fechaVisita;
        set
        {
            _fechaVisita = value;
        }
    }
}
