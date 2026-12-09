using Microsoft.EntityFrameworkCore;
using Multitool.Application.Interfaces.Identity;
using Multitool.Application.Models.Identity;
using Multitool.Domain.Enums;
using Multitool.Infrastructure.Data;

namespace Multitool.Api.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<AppDbContext>();
        db.Database.Migrate();

        SeedInitialAdminIfEmptyAsync(services).GetAwaiter().GetResult();
    }

    private static async Task SeedInitialAdminIfEmptyAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        if (await db.Users.IgnoreQueryFilters().AnyAsync())
        {
            return;
        }

        var configuration = services.GetRequiredService<IConfiguration>();
        var username = configuration["InitialAdmin:Username"];
        var password = configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            var logger = services.GetRequiredService<ILoggerFactory>()
                .CreateLogger(typeof(MigrationExtensions));
            logger.LogWarning(
                "No users exist and InitialAdmin:Username/InitialAdmin:Password are not configured. Skipping initial admin seed.");
            return;
        }

        var userService = services.GetRequiredService<IUserService>();
        await userService.CreateUserAsync(new CreateUserRequest(
            username,
            password,
            UserRole.Admin));

        var loggerAfter = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger(typeof(MigrationExtensions));
        loggerAfter.LogInformation("Initial admin user '{Username}' created.", username);
    }
}
