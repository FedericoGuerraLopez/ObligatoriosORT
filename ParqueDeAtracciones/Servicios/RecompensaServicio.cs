using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class RecompensaServicio : IRecompensaServicio
{
    private readonly IRepoRecompensa _recompensaRepo;
    private readonly IRepoCanje _canjeRepo;
    private readonly IUsuarioServicio _usuarioServicio;
    private readonly IPuntuacionServicio _puntuacionServicio;
    private readonly IFechaHoraServicio _reloj;

    public RecompensaServicio(
        IRepoRecompensa recompensaRepo,
        IRepoCanje canjeRepo,
        IUsuarioServicio usuarioServicio,
        IPuntuacionServicio puntuacionServicio,
        IFechaHoraServicio reloj)
    {
        _recompensaRepo = recompensaRepo;
        _canjeRepo = canjeRepo;
        _usuarioServicio = usuarioServicio;
        _puntuacionServicio = puntuacionServicio;
        _reloj = reloj;
    }

    public Guid CrearRecompensa(Recompensa r)
    {
        ArgumentNullException.ThrowIfNull(r);

        if (_recompensaRepo.NombreEnUso(r.Nombre))
        {
            throw new ArgumentException("El nombre ya está en uso");
        }

        return _recompensaRepo.AgregarRecompensa(r);
    }

    public Guid CanjearRecompensa(Guid usuarioId, Guid recompensaId)
    {
        Usuario usuario = _usuarioServicio.ObtenerUsuarioPorID(usuarioId);
        Recompensa? recompensa = _recompensaRepo.ObtenerRecompensa(recompensaId);
        if (recompensa is null)
        {
            throw new KeyNotFoundException();
        }

        if (recompensa.CantidadDisponible <= 0)
        {
            throw new InvalidOperationException("No hay stock disponible");
        }

        if (!string.IsNullOrEmpty(recompensa.NivelMembresiaRequerido))
        {
            var rolVisitante = usuario.Roles?.OfType<RolVisitante>().FirstOrDefault();
            var nivelUsr = rolVisitante?.NivelMembresia;
            if (!string.Equals(nivelUsr, recompensa.NivelMembresiaRequerido, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Nivel de membresía insuficiente");
            }
        }

        var saldo = _puntuacionServicio.ObtenerSaldo(usuarioId);
        if (saldo < recompensa.CostoPuntos)
        {
            throw new InvalidOperationException("No tiene puntos suficientes");
        }

        var canje = new Canje
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            RecompensaId = recompensaId,
            Fecha = _reloj.ObtenerAhora(),
            PuntosDebitados = recompensa.CostoPuntos
        };
        _canjeRepo.AgregarCanje(canje);

        recompensa.CantidadDisponible -= 1;
        _recompensaRepo.ModificarRecompensa(recompensaId, recompensa);
        _recompensaRepo.GuardarCambios();

        _puntuacionServicio.RegistrarEvento(
            usuarioId,
            origen: "Canje",
            detalle: recompensa.Nombre,
            puntos: -recompensa.CostoPuntos,
            estrategiaNombre: "N/A"
        );

        return canje.Id;
    }
}
