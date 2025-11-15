using System.Reflection;
using Dominio;
using Servicios.Interfaces;

namespace Servicios;
public class EstrategiaLogic : IEstrategiaLogic
{
    private readonly IFechaHoraServicio _fechaHoraServicio;

    public EstrategiaLogic(IFechaHoraServicio fechaHoraServicio)
    {
        _fechaHoraServicio = fechaHoraServicio;
    }

    public List<EstrategiaPuntuacion> GetAllEstrategias()
    {
        var pluginsPath = "./Plugins";
        if (!Directory.Exists(pluginsPath))
        {
            return new List<EstrategiaPuntuacion>();
        }

        var filePaths = Directory.GetFiles(pluginsPath);
        List<EstrategiaPuntuacion> availableEstrategias = new List<EstrategiaPuntuacion>();

        foreach (var file in filePaths)
        {
            if (FileIsDll(file))
            {
                FileInfo dllFile = new FileInfo(file);
                Assembly myAssembly = Assembly.LoadFile(dllFile.FullName);

                foreach (Type type in myAssembly.GetTypes())
                {
                    if (ImplementsRequiredBase(type))
                    {
                        EstrategiaPuntuacion? instance = (EstrategiaPuntuacion)Activator.CreateInstance(type);
                        if(instance != null)
                        {
                            instance.ConfigurarProveedorFecha(_fechaHoraServicio.ObtenerAhora);
                            availableEstrategias.Add(instance);
                        }
                    }
                }
            }
        }

        return availableEstrategias
            .OrderBy(e => e.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private bool FileIsDll(string file)
    {
        return file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase);
    }

    private bool ImplementsRequiredBase(Type type)
    {
        return typeof(EstrategiaPuntuacion).IsAssignableFrom(type)
               && !type.IsInterface
               && !type.IsAbstract;
    }
}
