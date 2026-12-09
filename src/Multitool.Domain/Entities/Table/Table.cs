using Multitool.Domain.Contracts;

namespace Multitool.Domain.Entities.Table;

public class Table : IUserEntity
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public List<TableColumn> Columns { get; set; } = new List<TableColumn>();
    public List<Row> Rows { get; set; } = new List<Row>();
}
