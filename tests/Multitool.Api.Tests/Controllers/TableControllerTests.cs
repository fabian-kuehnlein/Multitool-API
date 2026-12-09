using Moq;
using Multitool.Api.Controllers;
using Multitool.Application.Interfaces.Table;
using Multitool.Application.Models.Table;
using Multitool.Tests.Shared;
using Multitool.Tests.Shared.Assertions;

namespace Multitool.Api.Tests.Controllers;

public class TableControllerTests
{
    private readonly Mock<ITableService> _tableServiceMock;

    private List<TableOverviewModel> _getTableListResponse;
    private TableDetail _getTableResponse;
    private long _createTableResponse;

    private static readonly long TABLE_ID = TableTestData.DefaultTable.Id;
    private static readonly long COLUMN_ID = TableTestData.DefaultColumn.Id;
    private static readonly long ROW_ID = TableTestData.DefaultRow.Id;

    public TableControllerTests()
    {
        _tableServiceMock = new Mock<ITableService>();

        // Default responses
        _getTableListResponse = [TableTestData.DefaultTableOverview];
        _getTableResponse = TableTestData.DefaultTableDetail;
        _createTableResponse = TableTestData.DefaultTable.Id;
    }

    private TableController GetController()
    {
        _tableServiceMock.Reset();

        _tableServiceMock.Setup(s => s.GetTableListAsync())
            .ReturnsAsync(_getTableListResponse);

        _tableServiceMock.Setup(s => s.GetTableAsync(It.IsAny<long>()))
            .ReturnsAsync(_getTableResponse);

        _tableServiceMock.Setup(s => s.CreateTableAsync(It.IsAny<CreateTableRequest>()))
            .ReturnsAsync(_createTableResponse);

        _tableServiceMock.Setup(s => s.UpdateTableAsync(It.IsAny<long>(), It.IsAny<UpdateTableRequest>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.DeleteTableAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.CreateColumnAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.UpdateColumnAsync(It.IsAny<long>(), It.IsAny<UpdateColumnRequest>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.UpdateColumnOrderAsync(It.IsAny<List<UpdateColumnOrderRequest>>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.DeleteColumnAsync(It.IsAny<long>(), It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.CreateRowAsync(It.IsAny<long>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.UpdateRowOrderAsync(It.IsAny<List<RowOrderUpdateRequest>>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.DeleteRowsAsync(It.IsAny<long>(), It.IsAny<List<long>>()))
            .Returns(Task.CompletedTask);

        _tableServiceMock.Setup(s => s.UpsertCellAsync(It.IsAny<long>(), It.IsAny<long>(), It.IsAny<object?>()))
            .Returns(Task.CompletedTask);

        return new TableController(_tableServiceMock.Object);
    }

    // GET api/Table/tables

    [Fact]
    public async Task GetTableList_WhenTablesExist_ReturnsAllTables()
    {
        // Arrange
        var controller = GetController();

        // Act
        var result = await controller.GetTableList();

        // Assert
        AssertEx.Ok(result, _getTableListResponse);
        _tableServiceMock.Verify(s => s.GetTableListAsync(), Times.Once);
    }

    // GET api/Table/tables/{id}

    [Fact]
    public async Task GetTable_WhenTableExists_ReturnsTable()
    {
        // Arrange
        var controller = GetController();

        // Act
        var result = await controller.GetTable(TABLE_ID);

        // Assert
        AssertEx.Ok(result, _getTableResponse);
        _tableServiceMock.Verify(s => s.GetTableAsync(TABLE_ID), Times.Once);
    }

    // POST api/Table/tables

    [Fact]
    public async Task CreateTable_WhenRequestIsValid_ReturnsCreated()
    {
        // Arrange
        var newTable = TableTestData.DefaultCreateTableRequest;
        var controller = GetController();

        // Act
        var result = await controller.CreateTable(newTable);

        // Assert
        AssertEx.Created(result, _createTableResponse);
        _tableServiceMock.Verify(s => s.CreateTableAsync(newTable), Times.Once);
    }

    // PUT api/Table/tables/{id}

    [Fact]
    public async Task UpdateTable_WhenTableExists_ReturnsNoContent()
    {
        // Arrange
        var updateTable = TableTestData.DefaultUpdateTableRequest;
        var controller = GetController();

        // Act
        var result = await controller.UpdateTable(TABLE_ID, updateTable);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.UpdateTableAsync(TABLE_ID, updateTable), Times.Once);
    }

    // DELETE api/Table/tables/{id}

    [Fact]
    public async Task DeleteTable_WhenTableExists_ReturnsNoContent()
    {
        // Arrange
        var controller = GetController();

        // Act
        var result = await controller.DeleteTable(TABLE_ID);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.DeleteTableAsync(TABLE_ID), Times.Once);
    }

    // POST api/Table/tables/{tableId}/columns

    [Fact]
    public async Task CreateColumn_WhenTableExists_ReturnsNoContent()
    {
        // Arrange
        var controller = GetController();

        // Act
        var result = await controller.CreateColumn(TABLE_ID);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.CreateColumnAsync(TABLE_ID), Times.Once);
    }

    // PUT api/Table/columns/{id}

    [Fact]
    public async Task UpdateColumn_WhenColumnExists_ReturnsNoContent()
    {
        // Arrange
        var updateColumn = TableTestData.DefaultUpdateColumnRequest;
        var controller = GetController();

        // Act
        var result = await controller.UpdateColumn(COLUMN_ID, updateColumn);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.UpdateColumnAsync(COLUMN_ID, updateColumn), Times.Once);
    }

    // PUT api/Table/columns/order

    [Fact]
    public async Task UpdateColumnOrder_WhenColumnsExist_ReturnsNoContent()
    {
        // Arrange
        var columns = new List<UpdateColumnOrderRequest> { new(1, 0), new(2, 1) };
        var controller = GetController();

        // Act
        var result = await controller.UpdateColumnOrder(columns);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.UpdateColumnOrderAsync(columns), Times.Once);
    }

    // DELETE api/Table/tables/{tableId}/columns/{columnId}

    [Fact]
    public async Task DeleteColumn_WhenColumnExists_ReturnsNoContent()
    {
        // Arrange
        var controller = GetController();

        // Act
        var result = await controller.DeleteColumn(TABLE_ID, COLUMN_ID);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.DeleteColumnAsync(TABLE_ID, COLUMN_ID), Times.Once);
    }

    // POST api/Table/tables/{tableId}/rows

    [Fact]
    public async Task CreateRow_WhenTableExists_ReturnsNoContent()
    {
        // Arrange
        var controller = GetController();

        // Act
        var result = await controller.CreateRow(TABLE_ID);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.CreateRowAsync(TABLE_ID), Times.Once);
    }

    // PUT api/Table/rows/order

    [Fact]
    public async Task UpdateRowOrder_WhenRowsExist_ReturnsNoContent()
    {
        // Arrange
        var rows = new List<RowOrderUpdateRequest> { new(1, 0), new(2, 1) };
        var controller = GetController();

        // Act
        var result = await controller.UpdateRowOrder(rows);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.UpdateRowOrderAsync(rows), Times.Once);
    }

    // DELETE api/Table/tables/{tableId}/rows

    [Fact]
    public async Task DeleteRows_WhenRowsExist_ReturnsNoContent()
    {
        // Arrange
        var rowIds = new List<long> { ROW_ID };
        var controller = GetController();

        // Act
        var result = await controller.DeleteRows(TABLE_ID, rowIds);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.DeleteRowsAsync(TABLE_ID, rowIds), Times.Once);
    }

    // PUT api/Table/rows/{rowId}/cells/{columnId}

    [Fact]
    public async Task SetCell_WhenRequestIsValid_ReturnsNoContent()
    {
        // Arrange
        var value = "test value";
        var controller = GetController();

        // Act
        var result = await controller.SetCell(ROW_ID, COLUMN_ID, value);

        // Assert
        AssertEx.NoContent(result);
        _tableServiceMock.Verify(s => s.UpsertCellAsync(ROW_ID, COLUMN_ID, value), Times.Once);
    }
}
