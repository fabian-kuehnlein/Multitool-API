namespace Multitool.Application.Models.Table;

public record CreateRowRequest(
    Dictionary<long, object?> Cells
);
