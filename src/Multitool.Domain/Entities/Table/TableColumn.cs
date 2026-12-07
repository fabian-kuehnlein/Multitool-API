using Multitool.Domain.Enums;

namespace Multitool.Domain.Entities.Table;

public class TableColumn
{
    public long Id { get; set; }
    public long TableId { get; set; }
    public Table Table { get; set; } = default!;
    public string Name { get; set; } = default!;
    public CustomDataType DataType { get; set; }
    public int ColOrder { get; set; }
}
