using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Enums;
using Multitool.Infrastructure.Repositories.Table;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Infrastructure.Tests;

[Collection("PostgreSQL integration tests")]
public class TableRepositoryTests : RepositoryTestBase
{
    private readonly TableRepository _sut;

    public TableRepositoryTests(PostgresFixture fixture) : base(fixture)
    {
        _sut = new TableRepository(Context);
    }

    private static Multitool.Domain.Entities.Table.Table CreateTable(string name)
    {
        var table = TableTestData.DefaultTable;
        table.Id = 0;
        table.Name = name;
        return table;
    }

    private static TableColumn CreateColumn(string name, int colOrder, CustomDataType dataType = CustomDataType.String)
    {
        var column = TableTestData.DefaultColumn;
        column.Id = 0;
        column.TableId = 0;
        column.Name = name;
        column.ColOrder = colOrder;
        column.DataType = dataType;
        return column;
    }

    private static Row CreateRow(int rowOrder)
    {
        var row = TableTestData.DefaultRow;
        row.Id = 0;
        row.TableId = 0;
        row.RowOrder = rowOrder;
        return row;
    }

    // GetTableListAsync

    [Fact]
    public async Task GetTableListAsync_WhenTablesExist_ReturnsAllTablesSortedByName()
    {
        // Arrange
        Context.Tables.AddRange(
            CreateTable("B"),
            CreateTable("A")
        );
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetTableListAsync();

        // Assert
        AssertEx.AreEqual(2, result.Count);
        AssertEx.AreEqual("A", result[0].Name);
        AssertEx.AreEqual("B", result[1].Name);
    }

    // GetTableAsync

    [Fact]
    public async Task GetTableAsync_WhenTableExists_ReturnsTableWithColumnsAndRows()
    {
        // Arrange
        var table = TableTestData.DefaultTable;
        table.Columns.Add(CreateColumn("Col 1", 0));
        table.Rows.Add(CreateRow(0));
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetTableAsync(table.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(table.Name, result!.Name);
        AssertEx.AreEqual(1, result.Columns.Count);
        AssertEx.AreEqual(1, result.Rows.Count);
    }

    [Fact]
    public async Task GetTableAsync_WhenTableDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetTableAsync(999);

        // Assert
        Assert.Null(result);
    }

    // CreateTableAsync

    [Fact]
    public async Task CreateTableAsync_WhenTableIsValid_AddsTableToDatabase()
    {
        // Arrange
        var table = CreateTable("Test Table");

        // Act
        var id = await _sut.CreateTableAsync(table);

        // Assert
        Assert.True(id > 0);
        var dbTable = await Context.Tables.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        Assert.NotNull(dbTable);
        AssertEx.AreEqual("Test Table", dbTable!.Name);
    }

    // UpdateTableAsync

    [Fact]
    public async Task UpdateTableAsync_WhenTableExists_UpdatesName()
    {
        // Arrange
        var table = CreateTable("Old Name");
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        table.Name = "New Name";
        await _sut.UpdateTableAsync(table);

        // Assert
        var dbTable = await Context.Tables.AsNoTracking().FirstOrDefaultAsync(t => t.Id == table.Id);
        Assert.NotNull(dbTable);
        AssertEx.AreEqual("New Name", dbTable!.Name);
    }

    // DeleteTableAsync

    [Fact]
    public async Task DeleteTableAsync_WhenTableExists_RemovesTable()
    {
        // Arrange
        var table = CreateTable("To Delete");
        var col = CreateColumn("Col", 0);
        table.Columns.Add(col);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.DeleteTableAsync(table.Id);

        // Assert
        var dbTable = await Context.Tables.AsNoTracking().FirstOrDefaultAsync(t => t.Id == table.Id);
        Assert.Null(dbTable);
        var dbCol = await Context.TableColumns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == col.Id);
        Assert.Null(dbCol);
    }

    // CreateColumnAsync

    [Fact]
    public async Task CreateColumnAsync_WhenCalled_AddsDefaultColumn()
    {
        // Arrange
        var table = CreateTable("Table");
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.CreateColumnAsync(table.Id);

        // Assert
        var dbCols = await Context.TableColumns.Where(c => c.TableId == table.Id).ToListAsync();
        AssertEx.AreEqual(1, dbCols.Count);
        AssertEx.AreEqual("Neue Spalte", dbCols[0].Name);
        AssertEx.AreEqual(CustomDataType.String, dbCols[0].DataType);
        AssertEx.AreEqual(0, dbCols[0].ColOrder);
    }

    // UpdateColumnAsync

    [Fact]
    public async Task UpdateColumnAsync_WhenTypeChanged_ClearsCells()
    {
        // Arrange
        var table = CreateTable("Table");
        var col = CreateColumn("Col", 0);
        table.Columns.Add(col);
        table.Rows.Add(CreateRow(0));
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        var cell = new Cell { RowId = table.Rows[0].Id, ColumnId = col.Id, ValString = "Data" };
        Context.Cells.Add(cell);
        await Context.SaveChangesAsync();

        // Act
        col.DataType = CustomDataType.Int;
        await _sut.UpdateColumnAsync(col, typeChanged: true);

        // Assert
        var dbCells = await Context.Cells.Where(c => c.ColumnId == col.Id).ToListAsync();
        AssertEx.AreEqual(0, dbCells.Count);
    }

    // UpdateColumnOrderAsync

    [Fact]
    public async Task UpdateColumnOrderAsync_WhenCalled_UpdatesOrders()
    {
        // Arrange
        var table = CreateTable("Table");
        var c1 = CreateColumn("C1", 0);
        var c2 = CreateColumn("C2", 1);
        table.Columns.AddRange(c1, c2);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        c1.ColOrder = 5;
        c2.ColOrder = 10;
        await _sut.UpdateColumnOrderAsync([c1, c2]);

        // Assert
        var dbC1 = await Context.TableColumns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == c1.Id);
        var dbC2 = await Context.TableColumns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == c2.Id);
        AssertEx.AreEqual(5, dbC1!.ColOrder);
        AssertEx.AreEqual(10, dbC2!.ColOrder);
    }

    // DeleteColumnAsync

    [Fact]
    public async Task DeleteColumnAsync_WhenColumnExists_RemovesColumn()
    {
        // Arrange
        var table = CreateTable("Table");
        var col = CreateColumn("Col", 0);
        table.Columns.Add(col);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.DeleteColumnAsync(col.Id);

        // Assert
        var dbCol = await Context.TableColumns.AsNoTracking().FirstOrDefaultAsync(c => c.Id == col.Id);
        Assert.Null(dbCol);
    }

    // CreateRowAsync

    [Fact]
    public async Task CreateRowAsync_WhenCalled_AddsRow()
    {
        // Arrange
        var table = CreateTable("Table");
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.CreateRowAsync(table.Id);

        // Assert
        var dbRows = await Context.Rows.Where(r => r.TableId == table.Id).ToListAsync();
        AssertEx.AreEqual(1, dbRows.Count);
        AssertEx.AreEqual(0, dbRows[0].RowOrder);
    }

    // UpdateRowOrderAsync

    [Fact]
    public async Task UpdateRowOrderAsync_WhenCalled_UpdatesOrders()
    {
        // Arrange
        var table = CreateTable("Table");
        var r1 = CreateRow(0);
        var r2 = CreateRow(1);
        table.Rows.AddRange(r1, r2);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.UpdateRowOrderAsync(new Dictionary<long, int> { { r1.Id, 10 }, { r2.Id, 20 } });

        // Assert
        var dbR1 = await Context.Rows.AsNoTracking().FirstOrDefaultAsync(r => r.Id == r1.Id);
        var dbR2 = await Context.Rows.AsNoTracking().FirstOrDefaultAsync(r => r.Id == r2.Id);
        AssertEx.AreEqual(10, dbR1!.RowOrder);
        AssertEx.AreEqual(20, dbR2!.RowOrder);
    }

    // DeleteRowsAsync

    [Fact]
    public async Task DeleteRowsAsync_WhenRowsExist_RemovesRows()
    {
        // Arrange
        var table = CreateTable("Table");
        var r1 = CreateRow(0);
        var r2 = CreateRow(1);
        table.Rows.AddRange(r1, r2);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.DeleteRowsAsync(table.Id, [r1.Id]);

        // Assert
        var dbRows = await Context.Rows.Where(r => r.TableId == table.Id).ToListAsync();
        AssertEx.AreEqual(1, dbRows.Count);
        AssertEx.AreEqual(r2.Id, dbRows[0].Id);
    }

    // UpsertCellAsync

    [Fact]
    public async Task UpsertCellAsync_WhenCellDoesNotExist_CreatesCell()
    {
        // Arrange
        var table = CreateTable("Table");
        var col = CreateColumn("Col", 0, CustomDataType.String);
        var row = CreateRow(0);
        table.Columns.Add(col);
        table.Rows.Add(row);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        await _sut.UpsertCellAsync(row.Id, col.Id, CustomDataType.String, "hello");

        // Assert
        var dbCell = await Context.Cells.AsNoTracking().FirstOrDefaultAsync(c => c.RowId == row.Id && c.ColumnId == col.Id);
        Assert.NotNull(dbCell);
        AssertEx.AreEqual("hello", dbCell!.ValString);
    }

    [Fact]
    public async Task UpsertCellAsync_WhenCellExists_UpdatesCell()
    {
        // Arrange
        var table = CreateTable("Table");
        var col = CreateColumn("Col", 0, CustomDataType.Int);
        var row = CreateRow(0);
        table.Columns.Add(col);
        table.Rows.Add(row);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();
        Context.Cells.Add(new Cell { RowId = row.Id, ColumnId = col.Id, ValInt = 1 });
        await Context.SaveChangesAsync();

        // Act
        await _sut.UpsertCellAsync(row.Id, col.Id, CustomDataType.Int, "2");

        // Assert
        var dbCell = await Context.Cells.AsNoTracking().FirstOrDefaultAsync(c => c.RowId == row.Id && c.ColumnId == col.Id);
        Assert.NotNull(dbCell);
        AssertEx.AreEqual(2L, dbCell!.ValInt);
    }

    // GetColumnAsync

    [Fact]
    public async Task GetColumnAsync_WhenColumnExists_ReturnsColumn()
    {
        // Arrange
        var table = CreateTable("Table");
        var col = CreateColumn("Col", 0);
        table.Columns.Add(col);
        Context.Tables.Add(table);
        await Context.SaveChangesAsync();

        // Act
        var result = await _sut.GetColumnAsync(col.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(col.Id, result!.Id);
    }

    [Fact]
    public async Task GetColumnAsync_WhenColumnDoesNotExist_ReturnsNull()
    {
        // Arrange

        // Act
        var result = await _sut.GetColumnAsync(999);

        // Assert
        Assert.Null(result);
    }
}
