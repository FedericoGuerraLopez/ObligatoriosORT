using Microsoft.EntityFrameworkCore;

namespace DataAccess;

public class InMemoryContextoSQLFactory
{
    public ContextoSQL CreateContextoDB()
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContextoSQL>();
        optionsBuilder.UseInMemoryDatabase("InMemoryDB");
        return new ContextoSQL(optionsBuilder.Options);
    }
}
