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
    public static void ApplyUserQueryFilters(this ModelBuilder modelBuilder, AppDbContext context)
    {
        var entityTypes = modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(IUserEntity).IsAssignableFrom(t.ClrType));
        var contextExpression = Expression.Constant(context);
        var currentUserId = Expression.Property(contextExpression, nameof(AppDbContext.CurrentUserId));

        // Every entity that carries its own user id.
        foreach (var entityType in entityTypes)
        {
            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var userId = Expression.Property(parameter, nameof(IUserEntity.UserId));
            var body = Expression.Equal(userId, currentUserId);

            modelBuilder.Entity(entityType.ClrType)
                .HasQueryFilter(Expression.Lambda(body, parameter));
        }

        // Table children do not implement IUserEntity; they inherit ownership via their table.
        modelBuilder.Entity<TableColumn>().HasQueryFilter(
            CreateTableChildFilter<TableColumn>(context, c => c.Table.UserId));
        modelBuilder.Entity<Row>().HasQueryFilter(
            CreateTableChildFilter<Row>(context, r => r.Table.UserId));
        modelBuilder.Entity<Cell>().HasQueryFilter(
            CreateTableChildFilter<Cell>(context, c => c.Row.Table.UserId));
    }

    private static Expression<Func<TEntity, bool>> CreateTableChildFilter<TEntity>(
        AppDbContext context,
        Expression<Func<TEntity, int>> userIdSelector)
        where TEntity : class
    {
        var parameter = Expression.Parameter(typeof(TEntity), "e");
        var replacement = new ParameterReplacingVisitor(userIdSelector.Parameters[0], parameter);
        var userId = replacement.Visit(userIdSelector.Body);
        var currentUserId = Expression.Property(
            Expression.Constant(context),
            nameof(AppDbContext.CurrentUserId));
        var body = Expression.Equal(userId!, currentUserId);
        return Expression.Lambda<Func<TEntity, bool>>(body, parameter);
    }

    private sealed class ParameterReplacingVisitor(
        ParameterExpression source,
        ParameterExpression target) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
            => node == source ? target : base.VisitParameter(node);
    }
}
