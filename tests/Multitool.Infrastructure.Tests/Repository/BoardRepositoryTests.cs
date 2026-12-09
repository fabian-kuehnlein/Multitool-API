using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Kanban;
using Multitool.Infrastructure.Repositories.Kanban;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Infrastructure.Tests;

[Collection("PostgreSQL integration tests")]
public class BoardRepositoryTests : RepositoryTestBase
{
    private readonly BoardRepository _sut;
    private int _ownerId;
    private int _memberId;
    private int _otherUserId;

    public BoardRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
        _sut = new BoardRepository(Context);
    }

    protected override async Task InitializeTestDataAsync()
    {
        var owner = BoardTestData.CreateUser("owner");
        var member = BoardTestData.CreateUser("member");
        var other = BoardTestData.CreateUser("other");

        Context.Users.AddRange(owner, member, other);
        await Context.SaveChangesAsync();

        _ownerId = owner.Id;
        _memberId = member.Id;
        _otherUserId = other.Id;
    }

    private async Task<(Board Board, Card Card)> CreateBoardWithCardAsync()
    {
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException("Owner not found"));
        board.Members.Add(await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException("Member not found"));
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        var column = board.Columns.OrderBy(c => c.Position).First();
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        card.Description = "d";
        Context.Cards.Add(card);
        await Context.SaveChangesAsync();

        return (board, card);
    }

    private async Task<(Board Board, Category Eligible, Category Second, Category NonKanban, Category Deleted)>
        CreateBoardWithCategoriesAsync(int ownerId, bool whitelistCategories = true)
    {
        var owner = await Context.Users.FindAsync(ownerId) ?? throw new InvalidOperationException("Owner not found");
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(ownerId);
        board.Members.Add(owner);

        var eligible = CategoryTestData.CreateKanbanCategory("Eligible");
        var second = CategoryTestData.CreateKanbanCategory("Second");
        var nonKanban = CategoryTestData.DefaultCategory;
        nonKanban.Id = 0;
        var deleted = CategoryTestData.DeletedKanbanCategory;
        deleted.Id = 0;
        eligible.UserId = ownerId;
        second.UserId = ownerId;
        nonKanban.UserId = ownerId;
        deleted.UserId = ownerId;

        Context.Categories.AddRange(eligible, second, nonKanban, deleted);
        if (whitelistCategories)
        {
            board.Categories.AddRange([eligible, second, nonKanban, deleted]);
        }

        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        return (board, eligible, second, nonKanban, deleted);
    }

    // GetBoardOverviewAsync

    [Fact]
    public async Task GetBoardOverviewAsync_WhenUserIsMember_ReturnsOverviewBoards()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException());
        board.Members.Add(await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException());
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetBoardOverviewAsync(_memberId);

        // Assert
        Assert.Single(result);
        AssertEx.AreEqual(board.Id, result[0].Id);
        AssertEx.AreEqual(board.Name, result[0].Name);
        AssertEx.AreEqual(board.Description, result[0].Description);
        AssertEx.AreEqual(board.CreatedAt, result[0].CreatedAt);
        AssertEx.AreEqual(2, result[0].Members.Count);
    }

    [Fact]
    public async Task GetBoardOverviewAsync_WhenUserIsNotMember_ReturnsEmptyList()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException());
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetBoardOverviewAsync(_otherUserId);

        // Assert
        Assert.Empty(result);
    }

    // GetBoardWithDetailsAsync

    [Fact]
    public async Task GetBoardWithDetailsAsync_WhenUserIsMember_ReturnsBoardWithDetails()
    {
        // Arrange
        var (board, card) = await CreateBoardWithCardAsync();

        // Act
        var result = await _sut.GetBoardWithDetailsAsync(board.Id, _memberId);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(board.Id, result!.Id);
        Assert.Equal(2, result.Members.Count);
        Assert.Equal(2, result.Columns.Count);
        Assert.Single(result.Columns.OrderBy(c => c.Position).First().Cards);
    }

    [Fact]
    public async Task GetBoardWithDetailsAsync_WhenUserIsNotMember_ReturnsNull()
    {
        // Arrange
        var (board, _) = await CreateBoardWithCardAsync();

        // Act
        var result = await _sut.GetBoardWithDetailsAsync(board.Id, _otherUserId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetBoardWithDetailsAsync_WhenUserIsMember_ReturnsOnlyEligibleWhitelistedCategories()
    {
        // Arrange
        var (board, eligible, second, nonKanban, deleted) = await CreateBoardWithCategoriesAsync(_ownerId);
        var member = await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException("Member not found");
        board.Members.Add(member);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetBoardWithDetailsAsync(board.Id, _memberId);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(2, result!.Categories.Count);
        Assert.Contains(result.Categories, c => c.Id == eligible.Id);
        Assert.Contains(result.Categories, c => c.Id == second.Id);
        Assert.DoesNotContain(result.Categories, c => c.Id == nonKanban.Id);
        Assert.DoesNotContain(result.Categories, c => c.Id == deleted.Id);
        AssertEx.AreEqual(eligible.Name, result.Categories.Single(c => c.Id == eligible.Id).Name);
        AssertEx.AreEqual(eligible.Color, result.Categories.Single(c => c.Id == eligible.Id).Color);
    }

    // GetBoardCategoriesForValidationAsync

    [Fact]
    public async Task GetBoardCategoriesForValidationAsync_WhenOwnerIsAnotherUser_ReturnsOnlyEligibleWhitelistedCategories()
    {
        // Arrange
        var (board, eligible, second, nonKanban, deleted) = await CreateBoardWithCategoriesAsync(_otherUserId);
        Context.ChangeTracker.Clear();

        // Act
        var result = await _sut.GetBoardCategoriesForValidationAsync(board.Id);

        // Assert
        AssertEx.AreEqual(2, result.Count);
        Assert.Contains(result, c => c.Id == eligible.Id);
        Assert.Contains(result, c => c.Id == second.Id);
        Assert.DoesNotContain(result, c => c.Id == nonKanban.Id);
        Assert.DoesNotContain(result, c => c.Id == deleted.Id);
        Assert.All(result, c => Assert.Equal(EntityState.Unchanged, Context.Entry(c).State));
    }

    [Fact]
    public async Task GetBoardCategoriesForValidationAsync_WhenBoardDoesNotExist_ReturnsEmptyList()
    {
        // Arrange

        // Act
        var result = await _sut.GetBoardCategoriesForValidationAsync(999);

        // Assert
        Assert.Empty(result);
    }

    // GetBoardForAccessCheckAsync

    [Fact]
    public async Task GetBoardForAccessCheckAsync_WhenBoardHasWhitelist_LoadsTrackedCategories()
    {
        // Arrange
        var (board, eligible, second, nonKanban, deleted) = await CreateBoardWithCategoriesAsync(_ownerId);
        Context.ChangeTracker.Clear();

        // Act
        var result = await _sut.GetBoardForAccessCheckAsync(board.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(4, result!.Categories.Count);
        Assert.Contains(result.Categories, c => c.Id == eligible.Id);
        Assert.Contains(result.Categories, c => c.Id == second.Id);
        Assert.Contains(result.Categories, c => c.Id == nonKanban.Id);
        Assert.Contains(result.Categories, c => c.Id == deleted.Id);
        Assert.All(result.Categories, c => Assert.Equal(EntityState.Unchanged, Context.Entry(c).State));
    }

    [Fact]
    public async Task GetBoardForAccessCheckAsync_WhenBoardDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetBoardForAccessCheckAsync(999);

        // Assert
        Assert.Null(result);
    }

    // GetBoardByIdAsync

    [Fact]
    public async Task GetBoardByIdAsync_WhenBoardExists_ReturnsTrackedBoard()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var result = await _sut.GetBoardByIdAsync(board.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(board.Id, result!.Id);
        AssertEx.AreEqual(board.Name, result.Name);
        AssertEx.AreEqual(EntityState.Unchanged, Context.Entry(result).State);
    }

    [Fact]
    public async Task GetBoardByIdAsync_WhenBoardDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetBoardByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // GetColumnByIdAsync

    [Fact]
    public async Task GetColumnByIdAsync_WhenColumnExists_ReturnsColumnWithBoardMembers()
    {
        // Arrange
        var board = await CreateBoardWithCardAsync();
        var column = board.Board.Columns.OrderBy(c => c.Position).First();
        Context.ChangeTracker.Clear();

        // Act
        var result = await _sut.GetColumnByIdAsync(column.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(column.Id, result!.Id);
        Assert.NotNull(result.Board);
        AssertEx.AreEqual(2, result.Board.Members.Count);
        AssertEx.AreEqual(EntityState.Unchanged, Context.Entry(result).State);
    }

    [Fact]
    public async Task GetColumnByIdAsync_WhenColumnDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetColumnByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // AddBoardMemberAsync / RemoveBoardMemberAsync

    [Fact]
    public async Task AddBoardMemberAsync_WhenUserAdded_AddsJoinRow()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException());
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        var trackedBoard = await Context.Boards.Include(b => b.Members).FirstAsync(b => b.Id == board.Id);
        var user = await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException();

        // Act
        await _sut.AddBoardMemberAsync(trackedBoard, user);

        // Assert
        var reloaded = await Context.Boards
            .Include(b => b.Members)
            .AsNoTracking()
            .FirstAsync(b => b.Id == board.Id);
        Assert.Contains(reloaded.Members, u => u.Id == _memberId);
    }

    [Fact]
    public async Task AddBoardMemberAsync_WhenUserIsAlreadyMember_DoesNotDuplicateJoinRow()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException());
        board.Members.Add(await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException());
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        var trackedBoard = await Context.Boards.Include(b => b.Members).FirstAsync(b => b.Id == board.Id);
        var member = trackedBoard.Members.First(u => u.Id == _memberId);

        // Act
        await _sut.AddBoardMemberAsync(trackedBoard, member);

        // Assert
        AssertEx.AreEqual(2, trackedBoard.Members.Count);
        Assert.Single(trackedBoard.Members, u => u.Id == _memberId);
        AssertEx.AreEqual(EntityState.Unchanged, Context.Entry(trackedBoard).State);
    }

    [Fact]
    public async Task RemoveBoardMemberAsync_WhenUserRemoved_RemovesJoinRow()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException());
        board.Members.Add(await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException());
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        var trackedBoard = await Context.Boards.Include(b => b.Members).FirstAsync(b => b.Id == board.Id);
        var user = trackedBoard.Members.First(u => u.Id == _memberId);

        // Act
        await _sut.RemoveBoardMemberAsync(trackedBoard, user);

        // Assert
        var reloaded = await Context.Boards
            .Include(b => b.Members)
            .AsNoTracking()
            .FirstAsync(b => b.Id == board.Id);
        Assert.DoesNotContain(reloaded.Members, u => u.Id == _memberId);
    }

    [Fact]
    public async Task RemoveBoardMemberAsync_WhenUserIsNotMember_LeavesBoardUnchanged()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        board.Members.Add(await Context.Users.FindAsync(_ownerId) ?? throw new InvalidOperationException());
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        var trackedBoard = await Context.Boards.Include(b => b.Members).FirstAsync(b => b.Id == board.Id);
        var nonMember = await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException();

        // Act
        await _sut.RemoveBoardMemberAsync(trackedBoard, nonMember);

        // Assert
        Assert.Single(trackedBoard.Members);
        AssertEx.AreEqual(_ownerId, trackedBoard.Members[0].Id);
        AssertEx.AreEqual(EntityState.Unchanged, Context.Entry(trackedBoard).State);
    }

    // SetBoardCategoriesAsync

    [Fact]
    public async Task SetBoardCategoriesAsync_WhenCategoriesAreProvided_ReplacesWhitelistAtomically()
    {
        // Arrange
        var (board, eligible, second, _, _) = await CreateBoardWithCategoriesAsync(_ownerId, whitelistCategories: false);
        var trackedBoard = await Context.Boards
            .Include(b => b.Categories)
            .FirstAsync(b => b.Id == board.Id);
        var trackedEligible = await Context.Categories.FirstAsync(c => c.Id == eligible.Id);
        var trackedSecond = await Context.Categories.FirstAsync(c => c.Id == second.Id);

        // Act
        await _sut.SetBoardCategoriesAsync(trackedBoard, [trackedEligible, trackedSecond]);

        // Assert
        Context.ChangeTracker.Clear();
        var reloaded = await Context.Boards
            .Include(b => b.Categories)
            .AsNoTracking()
            .FirstAsync(b => b.Id == board.Id);
        AssertEx.AreEqual(2, reloaded.Categories.Count);
        Assert.Contains(reloaded.Categories, c => c.Id == eligible.Id);
        Assert.Contains(reloaded.Categories, c => c.Id == second.Id);
    }

    [Fact]
    public async Task SetBoardCategoriesAsync_WhenCategoryIsRepeated_AddsOnlyOneJoinRow()
    {
        // Arrange
        var (board, eligible, _, _, _) = await CreateBoardWithCategoriesAsync(_ownerId, whitelistCategories: false);
        var trackedBoard = await Context.Boards
            .Include(b => b.Categories)
            .FirstAsync(b => b.Id == board.Id);
        var trackedEligible = await Context.Categories.FirstAsync(c => c.Id == eligible.Id);

        // Act
        await _sut.SetBoardCategoriesAsync(trackedBoard, [trackedEligible, trackedEligible]);

        // Assert
        Context.ChangeTracker.Clear();
        var reloaded = await Context.Boards
            .Include(b => b.Categories)
            .AsNoTracking()
            .FirstAsync(b => b.Id == board.Id);
        Assert.Single(reloaded.Categories);
        AssertEx.AreEqual(eligible.Id, reloaded.Categories[0].Id);
    }

    // UpdateColumnOrderAsync

    [Fact]
    public async Task UpdateColumnOrderAsync_WhenAllColumnsExist_UpdatesAllPositions()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        var first = board.Columns[0];
        var second = board.Columns[1];
        var positions = new Dictionary<long, int>
        {
            [first.Id] = 2,
            [second.Id] = 0
        };

        // Act
        var result = await _sut.UpdateColumnOrderAsync(board.Id, positions);

        // Assert
        Assert.True(result);
        Context.ChangeTracker.Clear();
        var saved = await Context.BoardColumns.AsNoTracking()
            .Where(c => c.BoardId == board.Id)
            .ToListAsync();
        AssertEx.AreEqual(2, saved.Count);
        AssertEx.AreEqual(2, saved.Single(c => c.Id == first.Id).Position);
        AssertEx.AreEqual(0, saved.Single(c => c.Id == second.Id).Position);
    }

    [Fact]
    public async Task UpdateColumnOrderAsync_WhenColumnBelongsToAnotherBoard_ReturnsFalseWithoutSaving()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        var otherBoard = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId, "Other");
        Context.Boards.AddRange(board, otherBoard);
        await Context.SaveChangesAsync();
        var ownColumn = board.Columns[0];
        var foreignColumn = otherBoard.Columns[0];
        var positions = new Dictionary<long, int>
        {
            [ownColumn.Id] = 9,
            [foreignColumn.Id] = 9
        };

        // Act
        var result = await _sut.UpdateColumnOrderAsync(board.Id, positions);

        // Assert
        Assert.False(result);
        Context.ChangeTracker.Clear();
        var savedOwn = await Context.BoardColumns.AsNoTracking().FirstAsync(c => c.Id == ownColumn.Id);
        var savedForeign = await Context.BoardColumns.AsNoTracking().FirstAsync(c => c.Id == foreignColumn.Id);
        AssertEx.AreEqual(0, savedOwn.Position);
        AssertEx.AreEqual(0, savedForeign.Position);
    }

    // CRUD basics

    [Fact]
    public async Task CreateBoardAsync_WhenBoardIsValid_AddsBoard()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId, "New board");

        // Act
        var id = await _sut.CreateBoardAsync(board);

        // Assert
        Assert.True(id > 0);
        var dbBoard = await Context.Boards.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        Assert.NotNull(dbBoard);
        AssertEx.AreEqual("New board", dbBoard!.Name);
    }

    [Fact]
    public async Task UpdateBoardAsync_WhenBoardExists_PersistsChanges()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        board.Name = "Updated board";
        board.Description = "Updated description";

        // Act
        await _sut.UpdateBoardAsync(board);

        // Assert
        Context.ChangeTracker.Clear();
        var updated = await Context.Boards.AsNoTracking().FirstAsync(b => b.Id == board.Id);
        AssertEx.AreEqual("Updated board", updated.Name);
        AssertEx.AreEqual("Updated description", updated.Description);
    }

    [Fact]
    public async Task DeleteBoardAsync_WhenBoardExists_RemovesBoard()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId, "Delete");
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();

        // Act
        await _sut.DeleteBoardAsync(board);

        // Assert
        var dbBoard = await Context.Boards.AsNoTracking().FirstOrDefaultAsync(b => b.Id == board.Id);
        Assert.Null(dbBoard);
    }

    [Fact]
    public async Task CreateColumnAsync_WhenColumnIsValid_AddsColumn()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        var column = BoardTestData.CreateNumberedColumns(1)[0];
        column.BoardId = board.Id;

        // Act
        var id = await _sut.CreateColumnAsync(column);

        // Assert
        Assert.True(id > 0);
        var created = await Context.BoardColumns.AsNoTracking().FirstAsync(c => c.Id == id);
        AssertEx.AreEqual(board.Id, created.BoardId);
        AssertEx.AreEqual(column.Name, created.Name);
        AssertEx.AreEqual(column.Position, created.Position);
    }

    [Fact]
    public async Task UpdateColumnAsync_WhenColumnExists_PersistsChanges()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        var column = board.Columns[0];
        column.Name = "Updated column";
        column.Position = 5;

        // Act
        await _sut.UpdateColumnAsync(column);

        // Assert
        Context.ChangeTracker.Clear();
        var updated = await Context.BoardColumns.AsNoTracking().FirstAsync(c => c.Id == column.Id);
        AssertEx.AreEqual("Updated column", updated.Name);
        AssertEx.AreEqual(5, updated.Position);
    }

    [Fact]
    public async Task DeleteColumnAsync_WhenColumnExists_RemovesColumn()
    {
        // Arrange
        var board = BoardTestData.CreateBoardWithTodoDoneColumns(_ownerId);
        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        var column = board.Columns[0];

        // Act
        await _sut.DeleteColumnAsync(column);

        // Assert
        var deleted = await Context.BoardColumns.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == column.Id);
        Assert.Null(deleted);
    }
}
