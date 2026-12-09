namespace Multitool.Application.Models.Table;

public record RowOrderUpdateRequest(
    long RowId,
    int RowOrder
);
