using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Multitool.Infrastructure.Data.Conventions;

/// <summary>
/// Treats all <see cref="DateTime"/> and <see cref="DateTime?"/> properties as wall-clock values
/// and maps them to PostgreSQL <c>timestamp without time zone</c>.
/// </summary>
public sealed class DateTimeConvention : IModelFinalizingConvention
{
    private static readonly ValueConverter<DateTime, DateTime> WallClockConverter = new(
        v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified),
        v => DateTime.SpecifyKind(v, DateTimeKind.Unspecified));

    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entity in modelBuilder.Metadata.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(WallClockConverter, fromDataAnnotation: false);
                    property.SetColumnType("timestamp without time zone", fromDataAnnotation: false);
                }
            }
        }
    }
}
