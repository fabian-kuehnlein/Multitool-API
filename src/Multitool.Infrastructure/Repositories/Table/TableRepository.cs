using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Enums;
using Multitool.Domain.Interfaces.Table;
using Multitool.Infrastructure.Data;

namespace Multitool.Infrastructure.Repositories.Table;

public class TableRepository(AppDbContext db) : ITableRepository
{
    public async Task<List<Multitool.Domain.Entities.Table.Table>> GetTableListAsync()
    {
        return await db.Tables
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new Multitool.Domain.Entities.Table.Table { Id = t.Id, Name = t.Name })
            .ToListAsync();
    }

    public async Task<Multitool.Domain.Entities.Table.Table?> GetTableAsync(long tableId)
    {
        return await db.Tables
            .AsNoTracking()
            .Where(t => t.Id == tableId)
            .Select(t => new Multitool.Domain.Entities.Table.Table
            {
                Id = t.Id,
                Name = t.Name,
                CreatedAt = t.CreatedAt,
                Columns = t.Columns
                    .OrderBy(c => c.ColOrder)
                    .Select(c => new TableColumn
                    {
                        Id = c.Id,
                        Name = c.Name,
                        DataType = c.DataType,
                        ColOrder = c.ColOrder
                    })
                    .ToList(),
                Rows = t.Rows
                    .OrderBy(r => r.RowOrder)
                    .Select(r => new Row
                    {
                        Id = r.Id,
                        RowOrder = r.RowOrder,
                        Cells = r.Cells.Select(c => new Cell
                        {
                            ColumnId = c.ColumnId,
                            ValString = c.ValString,
                            ValInt = c.ValInt,
                            ValDec = c.ValDec,
                            ValDate = c.ValDate,
                            ValBool = c.ValBool
                        }).ToList()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<long> CreateTableAsync(Multitool.Domain.Entities.Table.Table table)
    {
        db.Tables.Add(table);
        await db.SaveChangesAsync();

        return table.Id;
    }

    public async Task UpdateTableAsync(Multitool.Domain.Entities.Table.Table table)
    {
        db.Tables.Update(table);
        await db.SaveChangesAsync();
    }

    public async Task DeleteTableAsync(long tableId)
    {
        await db.Tables
            .Where(t => t.Id == tableId)
            .ExecuteDeleteAsync();
    }

    public async Task CreateColumnAsync(long tableId)
    {
        var maxOrder = await db.TableColumns
            .Where(c => c.TableId == tableId)
            .Select(c => (int?)c.ColOrder)
            .MaxAsync() ?? -1;

        var column = new TableColumn
        {
            TableId = tableId,
            Name = "Neue Spalte",
            DataType = CustomDataType.String,
            ColOrder = maxOrder + 1
        };

        await db.TableColumns.AddAsync(column);
        await db.SaveChangesAsync();
    }

    public async Task UpdateColumnAsync(TableColumn col, bool typeChanged)
    {
        if (typeChanged)
        {
            await db.Cells
                .Where(c => c.ColumnId == col.Id)
                .ExecuteDeleteAsync();
        }

        db.TableColumns.Update(col);
        await db.SaveChangesAsync();
    }

    public async Task UpdateColumnOrderAsync(List<TableColumn> columns)
    {
        var ids = columns.Select(c => c.Id).ToList();

        var oldColumns = await db.TableColumns
            .Where(c => ids.Contains(c.Id))
            .ToListAsync();

        foreach (var col in oldColumns)
        {
            var update = columns.FirstOrDefault(c => c.Id == col.Id);
            if (update is not null)
                col.ColOrder = update.ColOrder;
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteColumnAsync(long columnId)
    {
        await db.TableColumns
            .Where(c => c.Id == columnId)
            .ExecuteDeleteAsync();
    }

    public async Task CreateRowAsync(long tableId)
    {
        var maxOrder = await db.Rows
            .Where(r => r.TableId == tableId)
            .Select(r => (int?)r.RowOrder)
            .MaxAsync() ?? -1;

        var row = new Row
        {
            TableId = tableId,
            CreatedAt = DateTime.Now,
            RowOrder = maxOrder + 1
        };

        await db.Rows.AddAsync(row);
        await db.SaveChangesAsync();
    }

    public async Task UpdateRowOrderAsync(Dictionary<long, int> rowOrders)
    {
        var ids = rowOrders.Keys.ToList();

        var rows = await db.Rows
            .Where(r => ids.Contains(r.Id))
            .ToListAsync();

        foreach (var row in rows)
        {
            if (rowOrders.TryGetValue(row.Id, out var newOrder))
                row.RowOrder = newOrder;
        }

        await db.SaveChangesAsync();
    }

    public async Task DeleteRowsAsync(long tableId, List<long> rowIds)
    {
        await db.Rows
            .Where(r => r.TableId == tableId && rowIds.Contains(r.Id))
            .ExecuteDeleteAsync();
    }

    public async Task UpsertCellAsync(long rowId, long columnId, CustomDataType dataType, object? value)
    {
        var cell = await db.Cells
            .FirstOrDefaultAsync(c => c.RowId == rowId && c.ColumnId == columnId);

        if (cell is null)
        {
            cell = new Cell { RowId = rowId, ColumnId = columnId };
            db.Cells.Add(cell);
        }

        cell.ValString = null;
        cell.ValInt = null;
        cell.ValDec = null;
        cell.ValDate = null;
        cell.ValBool = null;

        switch (dataType)
        {
            case CustomDataType.String:
                cell.ValString = value?.ToString();
                break;

            case CustomDataType.Int when long.TryParse(value?.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var i):
                cell.ValInt = i;
                break;

            case CustomDataType.Decimal when decimal.TryParse(value?.ToString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var d):
                cell.ValDec = d;
                break;

            case CustomDataType.Date when DateTime.TryParse(value?.ToString(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt):
                cell.ValDate = dt;
                break;

            case CustomDataType.Bool when bool.TryParse(value?.ToString(), out var b):
                cell.ValBool = b;
                break;
        }

        await db.SaveChangesAsync();
    }

    public async Task<Multitool.Domain.Entities.Table.Table?> GetTableRawAsync(long tableId)
        => await db.Tables.FirstOrDefaultAsync(t => t.Id == tableId);

    public async Task<TableColumn?> GetColumnAsync(long columnId)
        => await db.TableColumns.FirstOrDefaultAsync(c => c.Id == columnId);

    public async Task<Row?> GetRowAsync(long rowId)
        => await db.Rows.FirstOrDefaultAsync(r => r.Id == rowId);

    public async Task<bool> TableExistsAsync(long tableId)
        => await db.Tables.AnyAsync(t => t.Id == tableId);

    public async Task<List<long>> GetExistingRowIdsAsync(long tableId, List<long> rowIds)
        => await db.Rows
            .Where(r => r.TableId == tableId && rowIds.Contains(r.Id))
            .Select(r => r.Id)
            .ToListAsync();
}
