using Moq;
using Multitool.Application.Models.Table;
using Multitool.Application.Services.Table;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Enums;
using Multitool.Domain.Exceptions;
using Multitool.Domain.Interfaces.Table;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Application.Tests;

public class TableServiceTests
{
    private readonly Mock<ITableRepository> _repositoryMock;

    private bool _tableExistsResponse;
    private List<Multitool.Domain.Entities.Table.Table> _getTableListResponse;
    private Multitool.Domain.Entities.Table.Table? _getTableResponse;
    private Multitool.Domain.Entities.Table.Table? _getTableRawResponse;
    private long _createTableResponse;
    private TableColumn? _getColumnResponse;
    private Row? _getRowResponse;
    private List<long> _getExistingRowIdsResponse;

    private static readonly long TABLE_ID = TableTestData.DefaultTable.Id;
    private static readonly long COLUMN_ID = TableTestData.DefaultColumn.Id;
    private static readonly long ROW_ID = TableTestData.DefaultRow.Id;

    private Table? _capturedUpdatedTable;
    private TableColumn? _capturedUpdatedColumn;
    private bool _capturedUpdateColumnTypeChanged;
    private Dictionary<long, int>? _capturedRowOrders;
    private List<TableColumn>? _capturedColumnOrder;

    public TableServiceTests()
    {
        MappingConfigBootstrapper.EnsureApplied();
        _capturedUpdatedTable = null;
        _capturedUpdatedColumn = null;
        _capturedUpdateColumnTypeChanged = false;
        _repositoryMock = new Mock<ITableRepository>();
        _tableExistsResponse = true;
        _getTableListResponse = new List<Multitool.Domain.Entities.Table.Table>();
        _getTableResponse = TableTestData.DefaultTable;
        _createTableResponse = 1;
        _getTableRawResponse = TableTestData.DefaultTable;
        _capturedRowOrders = null;
        _getColumnResponse = TableTestData.DefaultColumn;
        _getRowResponse = TableTestData.DefaultRow;
        _getExistingRowIdsResponse = new List<long>();
        _capturedColumnOrder = null;
    }

    private TableService GetService()
    {
        _repositoryMock.Setup(r => r.TableExistsAsync(It.IsAny<long>()))
            .ReturnsAsync(_tableExistsResponse);

        _repositoryMock.Setup(r => r.GetTableListAsync())
            .ReturnsAsync(_getTableListResponse);

        _repositoryMock.Setup(r => r.GetTableAsync(It.IsAny<long>()))
            .ReturnsAsync(_getTableResponse);

        _repositoryMock.Setup(r => r.CreateTableAsync(It.IsAny<Multitool.Domain.Entities.Table.Table>()))
            .ReturnsAsync(_createTableResponse);

        _repositoryMock.Setup(r => r.GetTableRawAsync(It.IsAny<long>()))
            .ReturnsAsync(_getTableRawResponse);

        _repositoryMock.Setup(r => r.UpdateTableAsync(It.IsAny<Multitool.Domain.Entities.Table.Table>()))
            .Callback<Multitool.Domain.Entities.Table.Table>(t => _capturedUpdatedTable = t)
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.DeleteTableAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.CreateColumnAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.GetColumnAsync(It.IsAny<long>()))
            .ReturnsAsync(_getColumnResponse);

        _repositoryMock.Setup(r => r.UpdateColumnAsync(It.IsAny<TableColumn>(), It.IsAny<bool>()))
            .Callback<TableColumn, bool>((c, changed) =>
            {
                _capturedUpdatedColumn = c;
                _capturedUpdateColumnTypeChanged = changed;
            })
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.UpdateColumnOrderAsync(It.IsAny<List<TableColumn>>()))
            .Callback<List<TableColumn>>(cols => _capturedColumnOrder = cols)
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.DeleteColumnAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.CreateRowAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.GetRowAsync(It.IsAny<long>()))
            .ReturnsAsync(_getRowResponse);

        _repositoryMock.Setup(r => r.UpdateRowOrderAsync(It.IsAny<Dictionary<long, int>>()))
            .Callback<Dictionary<long, int>>(d => _capturedRowOrders = d)
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.GetExistingRowIdsAsync(It.IsAny<long>(), It.IsAny<List<long>>()))
            .ReturnsAsync(_getExistingRowIdsResponse);

        _repositoryMock.Setup(r => r.DeleteRowsAsync(It.IsAny<long>(), It.IsAny<List<long>>()))
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.UpsertCellAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CustomDataType>(), It.IsAny<object?>()))
            .Returns(Task.CompletedTask);

        return new TableService(_repositoryMock.Object);
    }

    // GetTableListAsync

    [Fact]
    public async Task GetTableListAsync_WhenTablesExist_ReturnsAllTables()
    {
        // Arrange
        var tables = new List<Multitool.Domain.Entities.Table.Table> { TableTestData.DefaultTable };
        _getTableListResponse = tables;
        var service = GetService();

        // Act
        var result = await service.GetTableListAsync();

        // Assert
        AssertEx.AreEqual(1, result.Count);
        AssertEx.AreEqual(tables[0].Id, result[0].Id);
        AssertEx.AreEqual(tables[0].Name, result[0].Name);
    }

    // GetTableAsync

    [Fact]
    public async Task GetTableAsync_WhenTableExists_ReturnsTable()
    {
        // Arrange
        var table = TableTestData.DefaultTable;
        _getTableResponse = table;
        var service = GetService();

        // Act
        var result = await service.GetTableAsync(table.Id);

        // Assert
        Assert.NotNull(result);
        AssertEx.AreEqual(table.Id, result.Id);
        AssertEx.AreEqual(table.Name, result.Name);
    }

    [Fact]
    public async Task GetTableAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getTableResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.GetTableAsync(999);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    // CreateTableAsync

    [Fact]
    public async Task CreateTableAsync_WhenRequestIsValid_ReturnsNewId()
    {
        // Arrange
        var dto = TableTestData.DefaultCreateTableRequest;
        _createTableResponse = 42;
        var service = GetService();

        // Act
        var result = await service.CreateTableAsync(dto);

        // Assert
        AssertEx.AreEqual(42L, result);
        _repositoryMock.Verify(r => r.CreateTableAsync(It.Is<Multitool.Domain.Entities.Table.Table>(t =>
            t.Name == dto.Name &&
            t.CreatedAt.Date == DateTime.Now.Date &&
            t.Columns.Count == 1 &&
            t.Columns[0].Name == dto.Column.Name &&
            t.Columns[0].DataType == dto.Column.DataType &&
            t.Columns[0].ColOrder == dto.Column.ColOrder
        )), Times.Once);
    }

    // UpdateTableAsync

    [Fact]
    public async Task UpdateTableAsync_WhenTableExists_UpdatesTable()
    {
        // Arrange
        var table = TableTestData.DefaultTable;
        var dto = TableTestData.DefaultUpdateTableRequest;
        _getTableRawResponse = table;
        var service = GetService();

        // Act
        await service.UpdateTableAsync(table.Id, dto);

        // Assert
        _repositoryMock.Verify(r => r.GetTableRawAsync(TABLE_ID), Times.Once);
        _repositoryMock.Verify(r => r.UpdateTableAsync(It.IsAny<Multitool.Domain.Entities.Table.Table>()), Times.Once);

        Assert.NotNull(_capturedUpdatedTable);
        Assert.Equal(TABLE_ID, _capturedUpdatedTable!.Id);
        Assert.Equal(dto.Name, _capturedUpdatedTable.Name);
    }

    [Fact]
    public async Task UpdateTableAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getTableRawResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpdateTableAsync(TABLE_ID, TableTestData.DefaultUpdateTableRequest);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.UpdateTableAsync(It.IsAny<Multitool.Domain.Entities.Table.Table>()), Times.Never);
    }

    // DeleteTableAsync

    [Fact]
    public async Task DeleteTableAsync_WhenTableExists_DeletesTable()
    {
        // Arrange
        _tableExistsResponse = true;
        var service = GetService();

        // Act
        await service.DeleteTableAsync(TABLE_ID);

        // Assert
        _repositoryMock.Verify(r => r.DeleteTableAsync(TABLE_ID), Times.Once);
    }

    [Fact]
    public async Task DeleteTableAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _tableExistsResponse = false;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.DeleteTableAsync(TABLE_ID);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.DeleteTableAsync(It.IsAny<long>()), Times.Never);
    }

    // CreateColumnAsync

    [Fact]
    public async Task CreateColumnAsync_WhenTableExists_CreatesColumn()
    {
        // Arrange
        _tableExistsResponse = true;
        var service = GetService();

        // Act
        await service.CreateColumnAsync(TABLE_ID);

        // Assert
        _repositoryMock.Verify(r => r.CreateColumnAsync(TABLE_ID), Times.Once);
    }

    [Fact]
    public async Task CreateColumnAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _tableExistsResponse = false;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.CreateColumnAsync(TABLE_ID);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.CreateColumnAsync(It.IsAny<long>()), Times.Never);
    }

    // UpdateColumnAsync

    [Fact]
    public async Task UpdateColumnAsync_WhenColumnExists_UpdatesColumn()
    {
        // Arrange
        var existing = TableTestData.DefaultColumn;
        var dto = TableTestData.DefaultUpdateColumnRequest;
        _getColumnResponse = existing;
        var service = GetService();

        // Act
        await service.UpdateColumnAsync(existing.Id, dto);

        // Assert
        _repositoryMock.Verify(r => r.UpdateColumnAsync(
            It.IsAny<TableColumn>(),
            It.IsAny<bool>()
        ), Times.Once);

        Assert.NotNull(_capturedUpdatedColumn);
        Assert.Equal(COLUMN_ID, _capturedUpdatedColumn!.Id);
        Assert.Equal(dto.Name, _capturedUpdatedColumn.Name);
        Assert.Equal(dto.DataType, _capturedUpdatedColumn.DataType);
        Assert.Equal(dto.ColOrder, _capturedUpdatedColumn.ColOrder);
        Assert.True(_capturedUpdateColumnTypeChanged);
    }

    [Fact]
    public async Task UpdateColumnAsync_WhenDataTypeUnchanged_PassesTypeChangedFalse()
    {
        // Arrange
        var existing = TableTestData.DefaultColumn;
        var dto = TableTestData.DefaultUpdateColumnRequest with { DataType = existing.DataType };
        _getColumnResponse = existing;
        var service = GetService();

        // Act
        await service.UpdateColumnAsync(existing.Id, dto);

        // Assert
        _repositoryMock.Verify(r => r.UpdateColumnAsync(It.IsAny<TableColumn>(), false), Times.Once);
        Assert.NotNull(_capturedUpdatedColumn);
        Assert.Equal(COLUMN_ID, _capturedUpdatedColumn!.Id);
        Assert.Equal(dto.Name, _capturedUpdatedColumn.Name);
        Assert.Equal(dto.ColOrder, _capturedUpdatedColumn.ColOrder);
        Assert.False(_capturedUpdateColumnTypeChanged);
    }

    [Fact]
    public async Task UpdateColumnAsync_WhenColumnDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getColumnResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpdateColumnAsync(COLUMN_ID, TableTestData.DefaultUpdateColumnRequest);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.UpdateColumnAsync(It.IsAny<TableColumn>(), It.IsAny<bool>()), Times.Never);
    }

    // UpdateColumnOrderAsync

    [Fact]
    public async Task UpdateColumnOrderAsync_WhenCalled_UpdatesColumnOrder()
    {
        // Arrange
        var columns = new List<UpdateColumnOrderRequest>
        {
            new(TableTestData.DefaultColumn.Id, 0),
            new(2, 1)
        };
        var service = GetService();

        // Act
        await service.UpdateColumnOrderAsync(columns);

        // Assert
        _repositoryMock.Verify(r => r.UpdateColumnOrderAsync(It.Is<List<TableColumn>>(c =>
            c.Count == 2 &&
            c[0].Id == 1 && c[0].ColOrder == 0 &&
            c[1].Id == 2 && c[1].ColOrder == 1
        )), Times.Once);
        Assert.NotNull(_capturedColumnOrder);
        AssertEx.AreEqual(2, _capturedColumnOrder!.Count);
    }

    // DeleteColumnAsync

    [Fact]
    public async Task DeleteColumnAsync_WhenColumnBelongsToTable_DeletesColumn()
    {
        // Arrange
        var column = TableTestData.DefaultColumn;
        _getColumnResponse = column;
        var service = GetService();

        // Act
        await service.DeleteColumnAsync(column.TableId, column.Id);

        // Assert
        _repositoryMock.Verify(r => r.DeleteColumnAsync(COLUMN_ID), Times.Once);
    }

    [Fact]
    public async Task DeleteColumnAsync_WhenColumnDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getColumnResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.DeleteColumnAsync(TABLE_ID, COLUMN_ID);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Fact]
    public async Task DeleteColumnAsync_WhenColumnBelongsToDifferentTable_ThrowsNotFoundException()
    {
        // Arrange
        _getColumnResponse = TableTestData.DefaultColumn;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.DeleteColumnAsync(999, COLUMN_ID);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.DeleteColumnAsync(It.IsAny<long>()), Times.Never);
    }

    // CreateRowAsync

    [Fact]
    public async Task CreateRowAsync_WhenTableExists_CreatesRow()
    {
        // Arrange
        _tableExistsResponse = true;
        var service = GetService();

        // Act
        await service.CreateRowAsync(TABLE_ID);

        // Assert
        _repositoryMock.Verify(r => r.CreateRowAsync(TABLE_ID), Times.Once);
    }

    [Fact]
    public async Task CreateRowAsync_WhenTableDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _tableExistsResponse = false;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.CreateRowAsync(TABLE_ID);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.CreateRowAsync(It.IsAny<long>()), Times.Never);
    }

    // UpdateRowOrderAsync

    [Fact]
    public async Task UpdateRowOrderAsync_WhenCalled_UpdatesRowOrder()
    {
        // Arrange
        var rows = new List<RowOrderUpdateRequest>
        {
            new(1, 0),
            new(2, 1)
        };
        var service = GetService();

        // Act
        await service.UpdateRowOrderAsync(rows);

        // Assert
        _repositoryMock.Verify(r => r.UpdateRowOrderAsync(It.Is<Dictionary<long, int>>(d =>
            d.Count == 2 && d[1] == 0 && d[2] == 1
        )), Times.Once);
        Assert.NotNull(_capturedRowOrders);
        AssertEx.AreEqual(2, _capturedRowOrders!.Count);
        AssertEx.AreEqual(0, _capturedRowOrders[1]);
        AssertEx.AreEqual(1, _capturedRowOrders[2]);
    }

    // DeleteRowsAsync

    [Fact]
    public async Task DeleteRowsAsync_WhenAllRowsExist_DeletesRows()
    {
        // Arrange
        var rowIds = new List<long> { 1, 2 };
        _getExistingRowIdsResponse = rowIds;
        var service = GetService();

        // Act
        await service.DeleteRowsAsync(TABLE_ID, rowIds);

        // Assert
        _repositoryMock.Verify(r => r.GetExistingRowIdsAsync(TABLE_ID, rowIds), Times.Once);
        _repositoryMock.Verify(r => r.DeleteRowsAsync(TABLE_ID, rowIds), Times.Once);
    }

    [Fact]
    public async Task DeleteRowsAsync_WhenSomeRowsDoNotExist_ThrowsNotFoundException()
    {
        // Arrange
        var rowIds = new List<long> { 1, 2 };
        _getExistingRowIdsResponse = new List<long> { 1 };
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.DeleteRowsAsync(TABLE_ID, rowIds);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.GetExistingRowIdsAsync(TABLE_ID, rowIds), Times.Once);
        _repositoryMock.Verify(r => r.DeleteRowsAsync(It.IsAny<long>(), It.IsAny<List<long>>()), Times.Never);
    }

    // UpsertCellAsync

    [Theory]
    [InlineData(CustomDataType.String, "hello")]
    [InlineData(CustomDataType.Int, "42")]
    [InlineData(CustomDataType.Decimal, "3.14")]
    [InlineData(CustomDataType.Date, "2026-01-01")]
    [InlineData(CustomDataType.Bool, "true")]
    public async Task UpsertCellAsync_WhenValueIsValid_UpsertsCell(CustomDataType dataType, string value)
    {
        // Arrange
        _getRowResponse = TableTestData.DefaultRow;
        _getColumnResponse = new TableColumn { Id = COLUMN_ID, TableId = TABLE_ID, Name = "Col", DataType = dataType, ColOrder = 0 };
        var service = GetService();

        // Act
        await service.UpsertCellAsync(ROW_ID, COLUMN_ID, value);

        // Assert
        _repositoryMock.Verify(r => r.UpsertCellAsync(ROW_ID, COLUMN_ID, dataType, (object?)value), Times.Once);
    }

    [Fact]
    public async Task UpsertCellAsync_WhenRowDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getRowResponse = null;
        _getColumnResponse = TableTestData.DefaultColumn;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpsertCellAsync(ROW_ID, COLUMN_ID, "val");

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.UpsertCellAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CustomDataType>(), It.IsAny<object?>()), Times.Never);
    }

    [Fact]
    public async Task UpsertCellAsync_WhenColumnDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _getRowResponse = TableTestData.DefaultRow;
        _getColumnResponse = null;
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpsertCellAsync(ROW_ID, COLUMN_ID, "val");

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repositoryMock.Verify(r => r.UpsertCellAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CustomDataType>(), It.IsAny<object?>()), Times.Never);
    }

    [Theory]
    [InlineData(CustomDataType.Int, "not-a-number")]
    [InlineData(CustomDataType.Decimal, "not-a-number")]
    [InlineData(CustomDataType.Date, "not-a-date")]
    [InlineData(CustomDataType.Bool, "not-a-bool")]
    public async Task UpsertCellAsync_WhenValueIsInvalidForType_ThrowsArgumentException(CustomDataType dataType, string invalidValue)
    {
        // Arrange
        _getRowResponse = TableTestData.DefaultRow;
        _getColumnResponse = new TableColumn { Id = COLUMN_ID, TableId = TABLE_ID, Name = "Col", DataType = dataType, ColOrder = 0 };
        var service = GetService();

        // Act
        Func<Task> act = async () => await service.UpsertCellAsync(ROW_ID, COLUMN_ID, invalidValue);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(act);
        _repositoryMock.Verify(r => r.UpsertCellAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<CustomDataType>(), It.IsAny<object?>()), Times.Never);
    }
}
