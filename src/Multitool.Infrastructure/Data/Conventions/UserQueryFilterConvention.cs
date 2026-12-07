using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Contracts;
using Multitool.Domain.Entities.Table;

namespace Multitool.Infrastructure.Data.Conventions;

/// <summary>
/// Applies the per-user global query filters. These filters depend on the runtime
/// <see cref="Multitool.Domain.Interfaces.Context.IUserContext.UserId"/>, so they cannot live in parameterless
/// <see cref="Microsoft.EntityFrameworkCore.IEntityTypeConfiguration{TEntity}"/> classes.
/// </summary>
public static class UserQueryFilterConvention
{
    public static void ApplyUserQueryFilters(this ModelBuilder modelBuilder, int currentUserId)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(IUserEntity).IsAssignableFrom(t.ClrType));
                     
        // Every entity that carries its own user id.
        foreach (var entityType in entityTypes)
        {
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var userId = Expression.Property(parameter, nameof(IUserEntity.UserId));
            var body = Expression.Equal(userId, Expression.Constant(currentUserId));

            modelBuilder.Entity(entityType.ClrType)
                .HasQueryFilter(Expression.Lambda(body, parameter));
        }

        // Table children do not implement IUserEntity; they inherit ownership via their table.
        modelBuilder.Entity<TableColumn>().HasQueryFilter(c => c.Table.UserId == currentUserId);
        modelBuilder.Entity<Row>().HasQueryFilter(r => r.Table.UserId == currentUserId);
        modelBuilder.Entity<Cell>().HasQueryFilter(c => c.Row.Table.UserId == currentUserId);
    }
}
