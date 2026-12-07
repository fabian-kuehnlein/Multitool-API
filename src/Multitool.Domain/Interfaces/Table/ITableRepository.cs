using Multitool.Domain.Entities.Table;
using Multitool.Domain.Enums;

namespace Multitool.Domain.Interfaces.Table;

public interface ITableRepository
{
    Task<List<Multitool.Domain.Entities.Table.Table>> GetTableListAsync();
    Task<Multitool.Domain.Entities.Table.Table?> GetTableAsync(long tableId);
    Task<long> CreateTableAsync(Multitool.Domain.Entities.Table.Table table);
    Task UpdateTableAsync(Multitool.Domain.Entities.Table.Table table);
    Task DeleteTableAsync(long tableId);
    Task CreateColumnAsync(long tableId);
    Task UpdateColumnAsync(TableColumn column, bool typeChanged);
    Task UpdateColumnOrderAsync(List<TableColumn> columns);
    Task DeleteColumnAsync(long columnId);
    Task CreateRowAsync(long tableId);
    Task UpdateRowOrderAsync(Dictionary<long, int> rowOrders);
    Task DeleteRowsAsync(long tableId, List<long> rowIds);
    Task UpsertCellAsync(long rowId, long columnId, CustomDataType dataType, object? value);

    Task<Multitool.Domain.Entities.Table.Table?> GetTableRawAsync(long tableId);
    Task<TableColumn?> GetColumnAsync(long columnId);
    Task<Row?> GetRowAsync(long rowId);
    Task<bool> TableExistsAsync(long tableId);
    Task<List<long>> GetExistingRowIdsAsync(long tableId, List<long> rowIds);
}
