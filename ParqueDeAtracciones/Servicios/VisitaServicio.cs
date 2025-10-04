using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class VisitaServicio : IVisitaServicio
{
    private readonly IRepoVisita _repo;
    private readonly IFechaHoraServicio _fechaHora;
    private readonly IRepoUsuario _repoUsuario;
    private readonly IRepoAtraccion _repoAtraccion;

    public VisitaServicio(IRepoVisita repo, IFechaHoraServicio fechaHora, IRepoUsuario repoUsuario, IRepoAtraccion repoAtraccion)
    {
        _repo = repo;
        _fechaHora = fechaHora;
        _repoUsuario = repoUsuario;
        _repoAtraccion = repoAtraccion;
    }

    public Guid CrearVisita(Guid usuarioId, Guid atraccionId)
    {
        if (!_repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        if (!_repoAtraccion.ExisteAtraccion(atraccionId))
        {
            throw new KeyNotFoundException("Atracción no encontrada");
        }

        var ahora = _fechaHora.ObtenerAhora();

        var visita = new Visita
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            AtraccionId = atraccionId,
            FechaVisita = ahora
        };

        return _repo.Crear(visita);
    }

    public Visita ObtenerVisita(Guid id)
    {
        var v = _repo.ObtenerPorId(id);
        if(v == null)
        {
            throw new KeyNotFoundException("Visita no encontrada");
        }

        return v;
    }

    public List<Visita> ObtenerVisitasPorUsuario(Guid usuarioId)
    {
        if (!_repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        return _repo.ObtenerPorUsuario(usuarioId);
    }
}
