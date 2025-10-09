using Dominio;

namespace Servicios.Interfaces;

public interface IVisitaServicio
{
    public Guid CrearVisita(Guid usuarioId, Guid atraccionId);
    public Visita ObtenerVisita(Guid id);

    public List<Visita> ObtenerVisitasPorUsuario(Guid usuarioId);

    public List<Reporte> ReporteUsoAtracciones(DateTime desde, DateTime hasta);

    public void MarcarSalida(Guid visitaId);
}
