using Microsoft.EntityFrameworkCore;

namespace Multitool.Infrastructure.Data.Conventions;

public static class ConventionExtensions
{
    /// <summary>
    /// Registers the project-wide model conventions (snake_case naming and wall-clock timestamps).
    /// Call from <c>AppDbContext.ConfigureConventions</c>.
    /// </summary>
    public static void AddMultitoolConventions(this ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Add(_ => new SnakeCaseConvention());
        configurationBuilder.Conventions.Add(_ => new DateTimeConvention());
    }
}
