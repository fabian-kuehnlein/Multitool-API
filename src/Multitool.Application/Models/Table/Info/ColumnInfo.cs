using Multitool.Domain.Enums;

namespace Multitool.Application.Models.Table;

public record ColumnInfo
{
    public long Id { get; init; }
    public string Name { get; init; } = default!;
    public CustomDataType DataType { get; init; }
    public int ColOrder { get; init; }
}