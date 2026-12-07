using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Calendar;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Kanban;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Entities.Todo;
using Multitool.Domain.Entities.WorkTime;
using Multitool.Domain.Contracts;
using Multitool.Domain.Interfaces.Context;
using Multitool.Infrastructure.Data.Conventions;

namespace Multitool.Infrastructure.Data;

public class AppDbContext : DbContext
{
    private readonly IUserContext? _userContext;

    public AppDbContext(DbContextOptions<AppDbContext> options, IUserContext? userContext = null) : base(options)
    {
        _userContext = userContext;
    }

    // Calendar
    public DbSet<CalendarEvent> CalendarEvents { get; set; }

    // Identity
    public DbSet<User> Users { get; set; }

    // Kanban
    public DbSet<Board> Boards { get; set; }
    public DbSet<BoardColumn> BoardColumns { get; set; }
    public DbSet<Card> Cards { get; set; }

    // Shared
    public DbSet<Category> Categories { get; set; }
    public DbSet<Setting> Settings { get; set; }

    // Table
    public DbSet<Table> Tables { get; set; }
    public DbSet<TableColumn> TableColumns { get; set; }
    public DbSet<Row> Rows { get; set; }
    public DbSet<Cell> Cells { get; set; }

    // Todo
    public DbSet<Todo> Todos { get; set; }

    // WorkTime
    public DbSet<WorkDay> WorkDays { get; set; }

    /// <summary>
    /// Id of the currently authenticated user. Used as parameter for the global query filters.
    /// Without an authenticated user (e.g. design time) it is 0, so no user data is returned.
    /// </summary>
    private int CurrentUserId => _userContext?.UserId ?? 0;

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.AddMultitoolConventions();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ApplyUserQueryFilters(CurrentUserId);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        AssignUserIdToNewUserEntities();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        AssignUserIdToNewUserEntities();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// Automatically assigns the current user to newly added <see cref="IUserEntity"/> instances.
    /// This keeps the data isolation centralized and prevents services from having to pass the id around.
    /// </summary>
    private void AssignUserIdToNewUserEntities()
    {
        var userId = CurrentUserId;
        if (userId <= 0)
            return;

        var newEntities = ChangeTracker
            .Entries<IUserEntity>()
            .Where(entry => entry.State == EntityState.Added && entry.Entity.UserId == 0);

        foreach (var entry in newEntities)
            entry.Entity.UserId = userId;
    }
}
