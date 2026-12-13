using Microsoft.EntityFrameworkCore;
using PROG2231.Web.Data;

namespace PROG2231.Tests;

public static class DbContextFactory
{
    public static ApplicationDbContext CreateInMemoryContext()
    {
        DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: $"Prog2231TestDb_{Guid.NewGuid()}")
            .Options;

        ApplicationDbContext context = new ApplicationDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}