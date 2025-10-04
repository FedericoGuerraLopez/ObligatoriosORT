using DataAccess.Repositorios.Interfaces;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;

public class VisitaServicio(
    IRepoVisita repo,
    IFechaHoraServicio fechaHora,
    IRepoUsuario repoUsuario,
    IRepoAtraccion repoAtraccion)
    : IVisitaServicio
{
    public Guid CrearVisita(Guid usuarioId, Guid atraccionId)
    {
        if (!repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        if (!repoAtraccion.ExisteAtraccion(atraccionId))
        {
            throw new KeyNotFoundException("Atracción no encontrada");
        }

        DateTime ahora = fechaHora.ObtenerAhora();

        var visita = new Visita
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            AtraccionId = atraccionId,
            FechaVisita = ahora
        };

        return repo.Crear(visita);
    }

    public Visita ObtenerVisita(Guid id)
    {
        Visita? v = repo.ObtenerPorId(id);
        if(v == null)
        {
            throw new KeyNotFoundException("Visita no encontrada");
        }

        return v;
    }

    public List<Visita> ObtenerVisitasPorUsuario(Guid usuarioId)
    {
        if(!repoUsuario.ExisteUsuario(usuarioId))
        {
            throw new KeyNotFoundException("Usuario no encontrado");
        }

        return repo.ObtenerPorUsuario(usuarioId);
    }
}
