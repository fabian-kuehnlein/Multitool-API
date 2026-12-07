namespace Multitool.Application.Models.Table;

public record RowInfo
{
    public long Id { get; init; }
    public Dictionary<long, object?> Cells { get; init; } = new();
    public int RowOrder { get; init; }
}