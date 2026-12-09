namespace Multitool.Application.Models.Table;

public record UpdateColumnOrderRequest(
    long ColumnId,
    int ColOrder
);
