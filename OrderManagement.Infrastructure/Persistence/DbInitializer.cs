using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderManagement.Application.Abstractions;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence;

public static class DbInitializer
{
    /// <summary>Applies pending migrations and creates the demo users if they are missing.</summary>
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbInitializer));

        if (db.Database.IsRelational())
        {
            logger.LogInformation("Applying database migrations");
            await db.Database.MigrateAsync(cancellationToken);
        }

        var seedUsers = config.GetSection("SeedUsers").Get<List<SeedUser>>() ?? [];
        foreach (var seed in seedUsers)
        {
            if (await db.Users.AnyAsync(u => u.Username == seed.Username, cancellationToken)) continue;

            db.Users.Add(new User { Username = seed.Username, PasswordHash = hasher.Hash(seed.Password), Role = seed.Role });
            logger.LogInformation("Seeded user {Username} with role {Role}", seed.Username, seed.Role);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private sealed class SeedUser
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = Roles.User;
    }
}
