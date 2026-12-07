namespace Multitool.Application.Models.Table;

public record UpdateRowRequest(
    Dictionary<long, object?> Cells
);
