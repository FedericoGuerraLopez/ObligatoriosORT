using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace DataAccess;

[ExcludeFromCodeCoverage]
public class InMemoryContextoSQLFactory
{
    public ContextoSQL CreateContextoDB()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContextoSQL>();
        optionsBuilder.UseInMemoryDatabase("InMemoryDB");
        return new ContextoSQL(optionsBuilder.Options);
    }
}
