using Microsoft.EntityFrameworkCore;

namespace DataAccess;

[System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
public class InMemoryContextoSQLFactory
{
    public ContextoSQL CreateContextoDB()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContextoSQL>();
        optionsBuilder.UseInMemoryDatabase("InMemoryDB");
        return new ContextoSQL(optionsBuilder.Options);
    }
}
