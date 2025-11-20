using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class RecompensaServicio(
    IRepoRecompensa recompensaRepo,
    IRepoCanje canjeRepo,
    IUsuarioServicio usuarioServicio,
    IPuntuacionServicio puntuacionServicio,
    IFechaHoraServicio reloj)
    : IRecompensaServicio
{
    public Guid CrearRecompensa(Recompensa r)
    {
        ArgumentNullException.ThrowIfNull(r);

        if(recompensaRepo.NombreEnUso(r.Nombre!))
        {
            throw new ArgumentException("El nombre ya está en uso");
        }

        return recompensaRepo.AgregarRecompensa(r);
    }

    public Guid CanjearRecompensa(Guid usuarioId, Guid recompensaId)
    {
        Usuario usuario = usuarioServicio.ObtenerUsuarioPorID(usuarioId);
        Recompensa? recompensa = recompensaRepo.ObtenerRecompensa(recompensaId);
        if(recompensa is null)
        {
            throw new KeyNotFoundException();
        }

        if(recompensa.CantidadDisponible <= 0)
        {
            throw new InvalidOperationException("No hay stock disponible");
        }

        if(!string.IsNullOrEmpty(recompensa.NivelMembresiaRequerido))
        {
            var rolVisitante = usuario.Roles?.OfType<RolVisitante>().FirstOrDefault();
            var nivelUsr = rolVisitante?.NivelMembresia;
            if(!string.Equals(nivelUsr, recompensa.NivelMembresiaRequerido, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Nivel de membresía insuficiente");
            }
        }

        var saldo = puntuacionServicio.ObtenerSaldo(usuarioId);
        if(saldo < recompensa.CostoPuntos)
        {
            throw new InvalidOperationException("No tiene puntos suficientes");
        }

        var canje = new Canje
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            RecompensaId = recompensaId,
            Fecha = reloj.ObtenerAhora(),
            PuntosDebitados = recompensa.CostoPuntos
        };
        canjeRepo.AgregarCanje(canje);

        recompensa.CantidadDisponible -= 1;
        recompensaRepo.ModificarRecompensa(recompensaId, recompensa);
        recompensaRepo.GuardarCambios();

        puntuacionServicio.RegistrarEvento(
            usuarioId,
            origen: "Canje",
            detalle: recompensa.Nombre,
            puntos: -recompensa.CostoPuntos,
            estrategiaNombre: "N/A");

        return canje.Id;
    }

    public List<Recompensa> ObtenerRecompensas()
    {
        return recompensaRepo.ObtenerRecompensas();
    }
}
