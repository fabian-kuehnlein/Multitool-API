using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Multitool.Domain.Enums;

namespace Multitool.Infrastructure.Data.Converters;

/// <summary>
/// Stores <see cref="AppModule"/> values as lower-case strings (e.g. "todo", "kanban").
/// Moved out of <see cref="AppDbContext"/> so it can be reused by entity configurations.
/// </summary>
public sealed class AppModuleToStringConverter : ValueConverter<AppModule, string>
{
    public AppModuleToStringConverter()
        : base(
            v => v.ToString().ToLowerInvariant(),
            v => Enum.Parse<AppModule>(v, ignoreCase: true)) { }
}
