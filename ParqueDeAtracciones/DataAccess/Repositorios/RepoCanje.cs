using DataAccess.Repositorios.Interfaces;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositorios;

public class RepoCanje(ContextoSQL context) : IRepoCanje
{
    public void AgregarCanje(Canje canje)
    {
        ArgumentNullException.ThrowIfNull(canje);

        var existe = context.Set<Canje>()
            .AsNoTracking()
            .Any(c => c.Id == canje.Id);

        if(existe)
        {
            throw new ArgumentException($"Ya existe un canje con el Id {canje.Id}.");
        }

        context.Set<Canje>().Add(canje);
        context.SaveChanges();
    }
}
