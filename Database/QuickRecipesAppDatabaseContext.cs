using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace QuickRecipesApp.Database;
public sealed class QuickRecipesAppDatabaseContext(DbContextOptions<QuickRecipesAppDatabaseContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Partea aceasta va fi importanta pentru configurarea si maparea automata a entitatilor la tabela din baza de date
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }   
}