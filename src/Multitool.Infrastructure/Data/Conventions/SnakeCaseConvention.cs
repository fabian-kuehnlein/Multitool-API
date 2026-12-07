using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Multitool.Infrastructure.Data.Conventions;

/// <summary>
/// Applies snake_case naming to table names, implicitly named columns, keys and indexes.
/// Explicitly configured names (e.g. via <c>HasColumnName</c>/<c>HasDatabaseName</c>) are preserved.
/// This mirrors the naming logic that used to live at the end of <see cref="Data.AppDbContext.OnModelCreating"/>.
/// </summary>
public sealed class SnakeCaseConvention : IModelFinalizingConvention
{
    public void ProcessModelFinalizing(
        IConventionModelBuilder modelBuilder,
        IConventionContext<IConventionModelBuilder> context)
    {
        foreach (var entity in modelBuilder.Metadata.GetEntityTypes())
        {
            var tableName = entity.GetTableName();
            if (tableName is not null)
                entity.SetTableName(ToSnakeCase(tableName), fromDataAnnotation: false);

            foreach (var property in entity.GetProperties())
            {
                var columnName = property.GetColumnName();
                if (columnName == property.Name)
                    property.SetColumnName(ToSnakeCase(property.Name), fromDataAnnotation: false);
            }

            foreach (var key in entity.GetKeys())
            {
                var keyName = key.GetName();
                if (keyName is not null)
                    key.SetName(ToSnakeCase(keyName), fromDataAnnotation: false);
            }

            foreach (var index in entity.GetIndexes())
            {
                var indexName = index.GetDatabaseName();
                if (indexName is not null)
                    index.SetDatabaseName(ToSnakeCase(indexName), fromDataAnnotation: false);
            }
        }
    }

    private static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var startUnderscores = Regex.Match(input, @"^_+");
        return startUnderscores.Value + Regex
            .Replace(input, @"([a-z0-9])([A-Z])", "$1_$2")
            .ToLower();
    }
}
