using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class VisitaServicio : IVisitaServicio
{
    private readonly IRepoVisita _repo;
    private readonly IFechaHoraServicio _fechaHora;
    private readonly IRepoUsuario _repoUsuario;

    public VisitaServicio(IRepoVisita repo, IFechaHoraServicio fechaHora, IRepoUsuario repoUsuario)
    {
        _repo = repo;
        _fechaHora = fechaHora;
        _repoUsuario = repoUsuario;
    }

    public Guid CrearVisita(Guid usuarioId, Guid atraccionId)
    {
        if (!_repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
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
        throw new NotImplementedException();
    }
}
