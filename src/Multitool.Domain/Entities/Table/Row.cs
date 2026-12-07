namespace Multitool.Domain.Entities.Table;

public class Row
{
    public long Id { get; set; }
    public long TableId { get; set; }
    public Table Table { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public List<Cell> Cells { get; set; } = [];
    public int RowOrder { get; set; }
}
