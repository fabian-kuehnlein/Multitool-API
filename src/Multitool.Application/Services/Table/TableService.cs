using System.Globalization;
using Mapster;
using Multitool.Application.Interfaces.Table;
using Multitool.Application.Models.Table;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Enums;
using Multitool.Domain.Exceptions;
using Multitool.Domain.Interfaces.Table;

namespace Multitool.Application.Services.Table;

public class TableService(ITableRepository tableRepository) : ITableService
{
    public async Task<List<TableOverviewModel>> GetTableListAsync()
    {
        var list = await tableRepository.GetTableListAsync();
        return list.Adapt<List<TableOverviewModel>>();
    }

    public async Task<TableDetail> GetTableAsync(long tableId)
    {
        var table = await tableRepository.GetTableAsync(tableId);

        if (table == null)
            throw new NotFoundException($"Table with Id {tableId} not found");

        return table.Adapt<TableDetail>();
    }

    public async Task<long> CreateTableAsync(CreateTableRequest request)
    {
        var table = request.Adapt<Multitool.Domain.Entities.Table.Table>();

        return await tableRepository.CreateTableAsync(table);
    }

    public async Task UpdateTableAsync(long tableId, UpdateTableRequest request)
    {
        var existing = await tableRepository.GetTableRawAsync(tableId);

        if (existing == null)
            throw new NotFoundException($"Table with Id {tableId} not found");

        existing.Name = request.Name;

        await tableRepository.UpdateTableAsync(existing);
    }

    public async Task DeleteTableAsync(long tableId)
    {
        var exists = await tableRepository.TableExistsAsync(tableId);

        if (!exists)
            throw new NotFoundException($"Table with Id {tableId} not found");

        await tableRepository.DeleteTableAsync(tableId);
    }

    public async Task CreateColumnAsync(long tableId)
    {
        var exists = await tableRepository.TableExistsAsync(tableId);

        if (!exists)
            throw new NotFoundException($"Table with Id {tableId} not found");

        await tableRepository.CreateColumnAsync(tableId);
    }

    public async Task UpdateColumnAsync(long columnId, UpdateColumnRequest request)
    {
        var existing = await tableRepository.GetColumnAsync(columnId);

        if (existing == null)
            throw new NotFoundException($"Column with Id {columnId} not found");

        var typeChanged = existing.DataType != request.DataType;

        existing.Name = request.Name;
        existing.DataType = request.DataType;
        existing.ColOrder = request.ColOrder;

        await tableRepository.UpdateColumnAsync(existing, typeChanged);
    }

    public async Task UpdateColumnOrderAsync(List<UpdateColumnOrderRequest> columns)
        => await tableRepository.UpdateColumnOrderAsync(columns.Adapt<List<TableColumn>>());

    public async Task DeleteColumnAsync(long tableId, long columnId)
    {
        var column = await tableRepository.GetColumnAsync(columnId);

        if (column == null || column.TableId != tableId)
            throw new NotFoundException($"Column with Id {columnId} not found in table {tableId}");

        await tableRepository.DeleteColumnAsync(columnId);
    }

    public async Task CreateRowAsync(long tableId)
    {
        var exists = await tableRepository.TableExistsAsync(tableId);

        if (!exists)
            throw new NotFoundException($"Table with Id {tableId} not found");

        await tableRepository.CreateRowAsync(tableId);
    }

    public async Task UpdateRowOrderAsync(List<RowOrderUpdateRequest> rows)
    {
        var rowOrders = rows.ToDictionary(r => r.RowId, r => r.RowOrder);
        await tableRepository.UpdateRowOrderAsync(rowOrders);
    }

    public async Task DeleteRowsAsync(long tableId, List<long> rowIds)
    {
        var existingIds = await tableRepository.GetExistingRowIdsAsync(tableId, rowIds);
        var missing = rowIds.Except(existingIds).ToList();

        if (missing.Count > 0)
            throw new NotFoundException($"Rows not found in table {tableId}: {string.Join(", ", missing)}");

        await tableRepository.DeleteRowsAsync(tableId, rowIds);
    }

    public async Task UpsertCellAsync(long rowId, long columnId, object? newValue)
    {
        var row = await tableRepository.GetRowAsync(rowId);
        if (row == null)
            throw new NotFoundException($"Row with Id {rowId} not found");

        var column = await tableRepository.GetColumnAsync(columnId);
        if (column == null)
            throw new NotFoundException($"Column with Id {columnId} not found");

        if (!CanParseValue(column.DataType, newValue))
            throw new ArgumentException($"Unsupported data type or invalid value for type {column.DataType}: '{newValue}'");

        await tableRepository.UpsertCellAsync(rowId, columnId, column.DataType, newValue);
    }

    private static bool CanParseValue(CustomDataType dataType, object? value)
    {
        return dataType switch
        {
            CustomDataType.String => true,
            CustomDataType.Int => long.TryParse(value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out _),
            CustomDataType.Decimal => decimal.TryParse(value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out _),
            CustomDataType.Date => DateTime.TryParse(value?.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out _),
            CustomDataType.Bool => bool.TryParse(value?.ToString(), out _),
            _ => false
        };
    }
}
