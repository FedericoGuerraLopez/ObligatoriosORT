using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataAccess;

[ExcludeFromCodeCoverage]
public class ContextoSQLFactory : IDesignTimeDbContextFactory<ContextoSQL>
{
    public ContextoSQL CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ContextoSQL>();

        optionsBuilder.UseSqlServer(
            "Server=127.0.0.1;Database=DB;User Id=sa;Password=Passw1rd;TrustServerCertificate=true;");

        return new ContextoSQL(optionsBuilder.Options);
    }
}
