using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Kanban;
using Multitool.Infrastructure.Repositories.Kanban;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Infrastructure.Tests;

[Collection("PostgreSQL integration tests")]
public class CardRepositoryTests : RepositoryTestBase
{
    private readonly CardRepository _sut;
    private int _ownerId;
    private int _memberId;

    public CardRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
        _sut = new CardRepository(Context);
    }

    protected override async Task InitializeTestDataAsync()
    {
        var owner = BoardTestData.CreateUser("owner");
        var member = BoardTestData.CreateUser("member");

        Context.Users.AddRange(owner, member);
        await Context.SaveChangesAsync();

        _ownerId = owner.Id;
        _memberId = member.Id;
    }

    private async Task<Board> CreateBoardWithColumnsAsync(int columnCount = 2, int? ownerId = null)
    {
        var boardOwnerId = ownerId ?? _ownerId;
        var owner = await Context.Users.FindAsync(boardOwnerId) ?? throw new InvalidOperationException();
        var member = await Context.Users.FindAsync(_memberId) ?? throw new InvalidOperationException();

        var board = BoardTestData.CreateBoardWithTodoDoneColumns(boardOwnerId);
        board.Columns.Clear();
        board.Columns.AddRange(BoardTestData.CreateNumberedColumns(columnCount));
        board.Members.Add(owner);
        board.Members.Add(member);

        Context.Boards.Add(board);
        await Context.SaveChangesAsync();
        return board;
    }

    // GetCardForOperationAsync

    [Fact]
    public async Task GetCardForOperationAsync_WhenCardExists_ReturnsCardWithBoardAndMembers()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        Context.Cards.Add(card);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetCardForOperationAsync(card.Id);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result!.Column.Board);
        Assert.Equal(2, result.Column.Board.Members.Count);
    }

    [Fact]
    public async Task GetCardForOperationAsync_WhenCategoryBelongsToBoardOwner_ReturnsCategoriesDespiteUserFilter()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync(ownerId: _memberId);
        var column = board.Columns.First();
        var category = CategoryTestData.CreateKanbanCategory("Owner category");
        category.UserId = _memberId;
        Context.Categories.Add(category);

        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _memberId);
        card.Categories.Add(category);
        Context.Cards.Add(card);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetCardForOperationAsync(card.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result!.Categories);
        AssertEx.AreEqual(category.Id, result.Categories[0].Id);
    }

    [Fact]
    public async Task GetCardForOperationAsync_WhenCardDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetCardForOperationAsync(999);

        // Assert
        Assert.Null(result);
    }

    // GetCardByIdAsync

    [Fact]
    public async Task GetCardByIdAsync_WhenCardExists_ReturnsTrackedCard()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        Context.Cards.Add(card);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var result = await _sut.GetCardByIdAsync(card.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(card.Id, result!.Id);
        AssertEx.AreEqual(card.Title, result.Title);
        AssertEx.AreEqual(EntityState.Unchanged, Context.Entry(result).State);
    }

    [Fact]
    public async Task GetCardByIdAsync_WhenCardDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetCardByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // MoveCardAsync

    [Fact]
    public async Task MoveCardAsync_WhenMovingToAnotherColumn_ClosesGapAndReordersTarget()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var colA = board.Columns.OrderBy(c => c.Position).First();
        var colB = board.Columns.OrderBy(c => c.Position).Last();

        var a1 = CardTestData.PersistableCard(colA.Id, "A1", 0, _ownerId);
        var a2 = CardTestData.PersistableCard(colA.Id, "A2", 1, _ownerId);
        var a3 = CardTestData.PersistableCard(colA.Id, "A3", 2, _ownerId);
        var b1 = CardTestData.PersistableCard(colB.Id, "B1", 0, _ownerId);
        var b2 = CardTestData.PersistableCard(colB.Id, "B2", 1, _ownerId);
        Context.Cards.AddRange(a1, a2, a3, b1, b2);
        await Context.SaveChangesAsync();

        var trackedA2 = await Context.Cards.FirstAsync(c => c.Id == a2.Id);

        // Act
        await _sut.MoveCardAsync(trackedA2, colB.Id, 1);

        // Assert
        var colACards = await Context.Cards.AsNoTracking()
            .Where(c => c.ColumnId == colA.Id)
            .OrderBy(c => c.Position)
            .ToListAsync();
        var colBCards = await Context.Cards.AsNoTracking()
            .Where(c => c.ColumnId == colB.Id)
            .OrderBy(c => c.Position)
            .ToListAsync();

        AssertEx.AreEqual(new[] { a1.Id, a3.Id }, colACards.Select(c => c.Id).ToArray());
        AssertEx.AreEqual(new[] { 0, 1 }, colACards.Select(c => c.Position).ToArray());

        AssertEx.AreEqual(new[] { b1.Id, a2.Id, b2.Id }, colBCards.Select(c => c.Id).ToArray());
        AssertEx.AreEqual(new[] { 0, 1, 2 }, colBCards.Select(c => c.Position).ToArray());
    }

    [Fact]
    public async Task MoveCardAsync_WhenPositionOutOfRange_ClampsPosition()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var colA = board.Columns.OrderBy(c => c.Position).First();
        var colB = board.Columns.OrderBy(c => c.Position).Last();

        var a1 = CardTestData.PersistableCard(colA.Id, "A1", 0, _ownerId);
        var b1 = CardTestData.PersistableCard(colB.Id, "B1", 0, _ownerId);
        Context.Cards.AddRange(a1, b1);
        await Context.SaveChangesAsync();

        var trackedA1 = await Context.Cards.FirstAsync(c => c.Id == a1.Id);

        // Act
        await _sut.MoveCardAsync(trackedA1, colB.Id, 99);

        // Assert
        var colBCards = await Context.Cards.AsNoTracking()
            .Where(c => c.ColumnId == colB.Id)
            .OrderBy(c => c.Position)
            .ToListAsync();

        AssertEx.AreEqual(new[] { b1.Id, a1.Id }, colBCards.Select(c => c.Id).ToArray());
        AssertEx.AreEqual(new[] { 0, 1 }, colBCards.Select(c => c.Position).ToArray());
    }

    [Fact]
    public async Task MoveCardAsync_WhenMovingWithinSameColumn_ReordersCards()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.OrderBy(c => c.Position).First();
        var first = CardTestData.PersistableCard(column.Id, "First", 0, _ownerId);
        var second = CardTestData.PersistableCard(column.Id, "Second", 1, _ownerId);
        var third = CardTestData.PersistableCard(column.Id, "Third", 2, _ownerId);
        Context.Cards.AddRange(first, second, third);
        await Context.SaveChangesAsync();
        var trackedFirst = await Context.Cards.FirstAsync(c => c.Id == first.Id);

        // Act
        await _sut.MoveCardAsync(trackedFirst, column.Id, 2);

        // Assert
        var cards = await Context.Cards.AsNoTracking()
            .Where(c => c.ColumnId == column.Id)
            .OrderBy(c => c.Position)
            .ToListAsync();
        AssertEx.AreEqual(new[] { second.Id, third.Id, first.Id }, cards.Select(c => c.Id).ToArray());
        AssertEx.AreEqual(new[] { 0, 1, 2 }, cards.Select(c => c.Position).ToArray());
    }

    // Join write operations (card categories)

    [Fact]
    public async Task CreateCardAsync_WhenCategoriesProvided_WritesJoinRows()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var category = CategoryTestData.CreateKanbanCategory("Kanban");
        category.UserId = _ownerId;
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();

        var trackedCategory = await Context.Categories.FirstAsync(c => c.Id == category.Id);
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);

        // Act
        await _sut.CreateCardAsync(card, [trackedCategory]);

        // Assert
        var reloaded = await Context.Cards
            .Include(c => c.Categories)
            .AsNoTracking()
            .FirstAsync(c => c.Id == card.Id);
        Assert.Single(reloaded.Categories);
        AssertEx.AreEqual(category.Id, reloaded.Categories[0].Id);
    }

    [Fact]
    public async Task CreateCardAsync_WhenNoCategoriesProvided_CreatesCardWithoutCategoryLinks()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var card = CardTestData.PersistableCard(column.Id, "Card without categories", 0, _ownerId);

        // Act
        var id = await _sut.CreateCardAsync(card, []);

        // Assert
        Assert.True(id > 0);
        var created = await Context.Cards
            .Include(c => c.Categories)
            .AsNoTracking()
            .FirstAsync(c => c.Id == id);
        AssertEx.AreEqual("Card without categories", created.Title);
        Assert.Empty(created.Categories);
    }

    [Fact]
    public async Task ReplaceCardCategoriesAsync_WhenCalled_ClearsAndAddsJoinRows()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var cat1 = CategoryTestData.CreateKanbanCategory("Cat1");
        var cat2 = CategoryTestData.CreateKanbanCategory("Cat2");
        var cat3 = CategoryTestData.CreateKanbanCategory("Cat3");
        cat1.UserId = _ownerId;
        cat2.UserId = _ownerId;
        cat3.UserId = _ownerId;
        Context.Categories.AddRange(cat1, cat2, cat3);
        await Context.SaveChangesAsync();

        var trackedCat1 = await Context.Categories.FirstAsync(c => c.Id == cat1.Id);
        var trackedCat2 = await Context.Categories.FirstAsync(c => c.Id == cat2.Id);
        var trackedCat3 = await Context.Categories.FirstAsync(c => c.Id == cat3.Id);

        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        await _sut.CreateCardAsync(card, [trackedCat1, trackedCat2]);

        var trackedCard = await Context.Cards.Include(c => c.Categories).FirstAsync(c => c.Id == card.Id);
        trackedCat3 = await Context.Categories.FirstAsync(c => c.Id == cat3.Id);

        // Act
        await _sut.ReplaceCardCategoriesAsync(trackedCard, [trackedCat3]);

        // Assert
        var reloaded = await Context.Cards
            .Include(c => c.Categories)
            .AsNoTracking()
            .FirstAsync(c => c.Id == card.Id);
        Assert.Single(reloaded.Categories);
        AssertEx.AreEqual(cat3.Id, reloaded.Categories[0].Id);
    }

    [Fact]
    public async Task ReplaceCardCategoriesAsync_WhenNoCategoriesProvided_ClearsAllJoinRows()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var category = CategoryTestData.CreateKanbanCategory("Category");
        category.UserId = _ownerId;
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        var trackedCategory = await Context.Categories.FirstAsync(c => c.Id == category.Id);
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        await _sut.CreateCardAsync(card, [trackedCategory]);
        var trackedCard = await Context.Cards.Include(c => c.Categories).FirstAsync(c => c.Id == card.Id);

        // Act
        await _sut.ReplaceCardCategoriesAsync(trackedCard, []);

        // Assert
        var reloaded = await Context.Cards
            .Include(c => c.Categories)
            .AsNoTracking()
            .FirstAsync(c => c.Id == card.Id);
        Assert.Empty(reloaded.Categories);
    }

    // UpdateCardAsync / DeleteCardAsync

    [Fact]
    public async Task UpdateCardAsync_WhenCardExists_PersistsChanges()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        Context.Cards.Add(card);
        await Context.SaveChangesAsync();
        card.Title = "Updated card";
        card.Description = "Updated description";

        // Act
        await _sut.UpdateCardAsync(card);

        // Assert
        Context.ChangeTracker.Clear();
        var updated = await Context.Cards.AsNoTracking().FirstAsync(c => c.Id == card.Id);
        AssertEx.AreEqual("Updated card", updated.Title);
        AssertEx.AreEqual("Updated description", updated.Description);
    }

    [Fact]
    public async Task DeleteCardAsync_WhenCardExists_RemovesCard()
    {
        // Arrange
        var board = await CreateBoardWithColumnsAsync();
        var column = board.Columns.First();
        var card = CardTestData.PersistableCard(column.Id, "Card", 0, _ownerId);
        Context.Cards.Add(card);
        await Context.SaveChangesAsync();

        // Act
        await _sut.DeleteCardAsync(card);

        // Assert
        var deleted = await Context.Cards.AsNoTracking().FirstOrDefaultAsync(c => c.Id == card.Id);
        Assert.Null(deleted);
    }
}
