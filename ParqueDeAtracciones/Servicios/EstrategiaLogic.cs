using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Dominio;
using Servicios.Interfaces;

[assembly: ExcludeFromCodeCoverage]

namespace Servicios;
public class EstrategiaLogic(IFechaHoraServicio fechaHoraServicio) : IEstrategiaLogic
{
    public List<EstrategiaPuntuacion> GetAllEstrategias()
    {
        var pluginsPath = "./Plugins";
        if (!Directory.Exists(pluginsPath))
        {
            return [];
        }

        var filePaths = Directory.GetFiles(pluginsPath);
        List<EstrategiaPuntuacion> availableEstrategias = [];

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
                            instance.ConfigurarProveedorFecha(fechaHoraServicio.ObtenerAhora);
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
