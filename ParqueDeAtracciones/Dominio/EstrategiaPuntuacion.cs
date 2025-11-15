namespace Dominio;

public abstract class EstrategiaPuntuacion
{
    public Guid Id { get; set; }
    public abstract string Nombre { get; }

    private Func<DateTime>? _proveedorFecha;

    protected virtual DateTime ObtenerFechaHoraActual()
    {
        return _proveedorFecha?.Invoke() ?? DateTime.Now;
    }

    public virtual void ConfigurarProveedorFecha(Func<DateTime> proveedor)
    {
        _proveedorFecha = proveedor;
    }

    public abstract int CalcularPuntuacion(Atraccion atraccion, Usuario usuario);
}
