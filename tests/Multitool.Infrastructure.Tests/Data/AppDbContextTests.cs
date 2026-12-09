using Microsoft.EntityFrameworkCore;
using Moq;
using Multitool.Domain.Entities.Calendar;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Entities.Todo;
using Multitool.Domain.Entities.WorkTime;
using Multitool.Domain.Enums;
using Multitool.Domain.Interfaces.Context;
using Multitool.Infrastructure.Data;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Infrastructure.Tests;

[Collection("PostgreSQL integration tests")]
public class AppDbContextTests : IAsyncLifetime
{
    private readonly DbContextOptions<AppDbContext> _options;
    private readonly Mock<IUserContext> _userContextMock;
    private readonly PostgresFixture _fixture;

    private static readonly int USER_ID = AuthTestData.DefaultUser.Id;
    private static readonly int OTHER_USER_ID = AuthTestData.DefaultUser.Id + 1;

    public AppDbContextTests(PostgresFixture fixture)
    {
        _fixture = fixture;

        _userContextMock = new Mock<IUserContext>();
        _userContextMock.SetupGet(c => c.UserId).Returns(USER_ID);

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(fixture.ConnectionString)
            .Options;
    }

    private AppDbContext CreateContext() => CreateContext(USER_ID);

    private AppDbContext CreateContext(int userId)
    {
        var userContextMock = new Mock<IUserContext>();
        userContextMock.SetupGet(c => c.UserId).Returns(userId);
        return new AppDbContext(_options, userContextMock.Object);
    }

    public Task InitializeAsync() => _fixture.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    // SaveChangesAsync

    [Fact]
    public async Task SaveChangesAsync_WhenNewUserEntitiesHaveNoUserId_AssignsCurrentUserId()
    {
        // Arrange
        await using var context = CreateContext();
        var category = new Category
        {
            Name = "Work",
            Color = "#FF0000",
            ApplicableModules = [AppModule.Todo]
        };
        var workDay = new WorkDay
        {
            Date = new DateTime(2026, 1, 1),
            BreakMinutes = 0,
            WorkMinutes = 480,
            OvertimeMinutes = 0,
            IsHomeOffice = false,
            Status = DayStatus.Normal,
            IsLocked = false
        };
        context.Categories.Add(category);
        context.WorkDays.Add(workDay);

        // Act
        await context.SaveChangesAsync();

        // Assert
        AssertEx.AreEqual(USER_ID, category.UserId);
        AssertEx.AreEqual(USER_ID, workDay.UserId);
    }

    [Fact]
    public async Task SaveChangesAsync_WhenNewUserEntityHasUserId_KeepsUserId()
    {
        // Arrange
        await using var context = CreateContext();
        var category = new Category
        {
            UserId = OTHER_USER_ID,
            Name = "Other",
            Color = "#00FF00",
            ApplicableModules = [AppModule.Todo]
        };
        context.Categories.Add(category);

        // Act
        await context.SaveChangesAsync();

        // Assert
        AssertEx.AreEqual(OTHER_USER_ID, category.UserId);
    }

    [Fact]
    public async Task SaveChangesAsync_WhenNoUserIsAuthenticated_DoesNotAssignUserId()
    {
        // Arrange
        await using var context = CreateContext(0);
        var category = new Category
        {
            Name = "Anonymous",
            Color = "#0000FF",
            ApplicableModules = [AppModule.Todo]
        };
        context.Categories.Add(category);

        // Act
        await context.SaveChangesAsync();

        // Assert
        AssertEx.AreEqual(0, category.UserId);
    }

    // Work days

    [Fact]
    public async Task WorkDays_WhenOtherUserDataExists_ReturnsOnlyCurrentUserData()
    {
        // Arrange
        await using var context = CreateContext();
        var own = WorkTimePlannerTestData.DefaultWorkDay;
        own.Id = 0;
        own.Date = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        own.Status = DayStatus.Normal;

        var other = WorkTimePlannerTestData.DefaultWorkDay;
        other.Id = 0;
        other.UserId = OTHER_USER_ID;
        other.Date = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Unspecified);
        other.Status = DayStatus.Normal;

        context.WorkDays.AddRange(own, other);
        await context.SaveChangesAsync();

        // Act
        var result = await context.WorkDays.AsNoTracking().ToListAsync();

        // Assert
        Assert.Single(result);
        AssertEx.AreEqual(own.Id, result[0].Id);
    }

    // Calendar events

    [Fact]
    public async Task CalendarEvents_WhenOtherUserDataExists_ReturnsOnlyCurrentUserData()
    {
        // Arrange
        await using var context = CreateContext();
        var ownCategory = CategoryTestData.DefaultCategory;
        ownCategory.Id = 0;
        var otherCategory = CategoryTestData.DefaultCategory;
        otherCategory.Id = 0;
        otherCategory.UserId = OTHER_USER_ID;
        context.Categories.AddRange(ownCategory, otherCategory);
        await context.SaveChangesAsync();

        var ownEvent = new CalendarEvent
        {
            UserId = USER_ID,
            Title = "Own",
            StartDateTime = DateTime.Now,
            IsAllDay = false,
            CategoryId = ownCategory.Id
        };
        var otherEvent = new CalendarEvent
        {
            UserId = OTHER_USER_ID,
            Title = "Other",
            StartDateTime = DateTime.Now,
            IsAllDay = false,
            CategoryId = otherCategory.Id
        };
        context.CalendarEvents.AddRange(ownEvent, otherEvent);
        await context.SaveChangesAsync();

        // Act
        var result = await context.CalendarEvents.AsNoTracking().ToListAsync();

        // Assert
        Assert.Single(result);
        AssertEx.AreEqual(ownEvent.Id, result[0].Id);
    }

    // Categories

    [Fact]
    public async Task Categories_WhenOtherUserDataExists_ReturnsOnlyCurrentUserData()
    {
        // Arrange
        await using var context = CreateContext();
        var own = CategoryTestData.DefaultCategory;
        own.Id = 0;
        own.Name = "Own";
        var other = CategoryTestData.DefaultCategory;
        other.Id = 0;
        other.UserId = OTHER_USER_ID;
        other.Name = "Other";
        context.Categories.AddRange(own, other);
        await context.SaveChangesAsync();

        // Act
        var result = await context.Categories.AsNoTracking().ToListAsync();

        // Assert
        Assert.Single(result);
        AssertEx.AreEqual(own.Id, result[0].Id);
    }

    // Settings

    [Fact]
    public async Task Settings_WhenOtherUserDataExists_ReturnsOnlyCurrentUserData()
    {
        // Arrange
        await using var context = CreateContext();
        context.Users.AddRange(
            new User
            {
                Id = USER_ID,
                Username = "settings-own",
                PasswordHash = "hash",
                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = OTHER_USER_ID,
                Username = "settings-other",
                PasswordHash = "hash",
                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            });
        context.Settings.AddRange(
            new Setting { UserId = USER_ID, Key = "own", Value = "1", UpdatedAt = DateTime.Now },
            new Setting { UserId = OTHER_USER_ID, Key = "other", Value = "2", UpdatedAt = DateTime.Now });
        await context.SaveChangesAsync();

        // Act
        var result = await context.Settings.AsNoTracking().ToListAsync();

        // Assert
        Assert.Single(result);
        AssertEx.AreEqual("own", result[0].Key);
    }

    // Todos

    [Fact]
    public async Task Todos_WhenOtherUserDataExists_ReturnsOnlyCurrentUserData()
    {
        // Arrange
        await using var context = CreateContext();
        var category = CategoryTestData.DefaultCategory;
        category.Id = 0;
        var otherCategory = CategoryTestData.DefaultCategory;
        otherCategory.Id = 0;
        otherCategory.UserId = OTHER_USER_ID;
        context.Categories.AddRange(category, otherCategory);
        await context.SaveChangesAsync();

        var ownTodo = new Todo
        {
            UserId = USER_ID,
            Title = "Own",
            CategoryId = category.Id,
            IsDone = false,
            CreationDateTime = DateTime.Now
        };
        var otherTodo = new Todo
        {
            UserId = OTHER_USER_ID,
            Title = "Other",
            CategoryId = otherCategory.Id,
            IsDone = false,
            CreationDateTime = DateTime.Now
        };
        context.Todos.AddRange(ownTodo, otherTodo);
        await context.SaveChangesAsync();

        // Act
        var result = await context.Todos.AsNoTracking().ToListAsync();

        // Assert
        Assert.Single(result);
        AssertEx.AreEqual(ownTodo.Id, result[0].Id);
    }

    // Tables and their children

    [Fact]
    public async Task TablesAndChildren_WhenOtherUserDataExists_ReturnsOnlyCurrentUserData()
    {
        // Arrange
        await using var context = CreateContext();
        var ownTable = new Multitool.Domain.Entities.Table.Table
        {
            UserId = USER_ID,
            Name = "Own",
            CreatedAt = DateTime.Now,
            Columns = [new TableColumn { Name = "Own Column", DataType = CustomDataType.String, ColOrder = 0 }],
            Rows = [new Row { CreatedAt = DateTime.Now, RowOrder = 0 }]
        };
        var otherTable = new Multitool.Domain.Entities.Table.Table
        {
            UserId = OTHER_USER_ID,
            Name = "Other",
            CreatedAt = DateTime.Now,
            Columns = [new TableColumn { Name = "Other Column", DataType = CustomDataType.String, ColOrder = 0 }],
            Rows = [new Row { CreatedAt = DateTime.Now, RowOrder = 0 }]
        };
        context.Tables.AddRange(ownTable, otherTable);
        await context.SaveChangesAsync();

        context.Cells.AddRange(
            new Cell { RowId = ownTable.Rows[0].Id, ColumnId = ownTable.Columns[0].Id, ValString = "own" },
            new Cell { RowId = otherTable.Rows[0].Id, ColumnId = otherTable.Columns[0].Id, ValString = "other" });
        await context.SaveChangesAsync();

        // Act
        var tables = await context.Tables.AsNoTracking().ToListAsync();
        var columns = await context.TableColumns.AsNoTracking().ToListAsync();
        var rows = await context.Rows.AsNoTracking().ToListAsync();
        var cells = await context.Cells.AsNoTracking().ToListAsync();

        // Assert
        Assert.Single(tables);
        AssertEx.AreEqual(ownTable.Id, tables[0].Id);
        Assert.Single(columns);
        AssertEx.AreEqual(ownTable.Columns[0].Id, columns[0].Id);
        Assert.Single(rows);
        AssertEx.AreEqual(ownTable.Rows[0].Id, rows[0].Id);
        Assert.Single(cells);
        AssertEx.AreEqual("own", cells[0].ValString);
    }
}
