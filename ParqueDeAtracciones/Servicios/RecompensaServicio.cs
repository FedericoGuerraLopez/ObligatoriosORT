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
        if (string.IsNullOrEmpty(r.Nombre))
        {
            throw new ArgumentException("El nombre no puede ser vacío");
        }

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

        if (recompensa.CostoPuntos <= 0)
        {
            throw new InvalidOperationException("La recompensa tiene costo inválido");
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

        return Guid.Empty;
    }
}
