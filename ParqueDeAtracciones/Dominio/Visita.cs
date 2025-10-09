namespace Dominio;

public class Visita
{
    private Guid? _atraccionId;
    private Guid? _id;
    private Guid? _usuarioId;
    private int _puntuacion;

    public Visita()
    {
        Id = Guid.NewGuid();
        UsuarioId = Guid.NewGuid();
        AtraccionId = Guid.NewGuid();
        FechaVisita = DateTime.UtcNow;
        Puntuacion = 0;
        Salio = false;
    }

    public Visita(Guid usuarioId, Guid atraccionId, DateTime fechaVisita)
    {
        Id = Guid.NewGuid();
        UsuarioId = usuarioId;
        AtraccionId = atraccionId;
        FechaVisita = fechaVisita;
        Puntuacion = 0;
    }

    public Guid Id
    {
        get => (Guid)_id!;
        set
        {
            if(value == Guid.Empty)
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
            if(value == Guid.Empty)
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
            if(value == Guid.Empty)
            {
                throw new ArgumentException("El AtraccionId no puede ser vacío.");
            }

            _atraccionId = value;
        }
    }

    public int Puntuacion
    {
        get => _puntuacion;
        set => _puntuacion = value;
    }

    public DateTime FechaVisita { get; set; }

    public bool Salio { get; set; }

    public void MarcarSalida()
    {
        if (Salio)
        {
            throw new InvalidOperationException("La visita ya fue marcada como salida.");
        }

        Salio = true;
    }
}
