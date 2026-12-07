using Multitool.Application.Models.Table;
using Multitool.Domain.Entities.Table;
using Multitool.Domain.Enums;

namespace Multitool.Tests.Shared;

public static class TableTestData
{
    public static Multitool.Domain.Entities.Table.Table DefaultTable => new()
    {
        Id = 1,
        UserId = AuthTestData.DefaultUser.Id,
        Name = "Test Table",
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    public static TableColumn DefaultColumn => new()
    {
        Id = 1,
        TableId = 1,
        Name = "Test Column",
        DataType = CustomDataType.String,
        ColOrder = 0
    };

    public static Row DefaultRow => new()
    {
        Id = 1,
        TableId = 1,
        RowOrder = 0,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    public static TableOverviewModel DefaultTableOverview => new(1, "Test Table");

    public static TableDetail DefaultTableDetail => new()
    {
        Id = 1,
        Name = "Test Table",
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        Columns = [new ColumnInfo { Id = 1, Name = "Test Column", DataType = CustomDataType.String, ColOrder = 0 }],
        Rows = [new RowInfo { Id = 1, RowOrder = 0, Cells = [] }]
    };

    public static CreateTableRequest DefaultCreateTableRequest => new(
        "New Table",
        new CreateColumnRequest("First Col", CustomDataType.String, 0)
    );

    public static UpdateTableRequest DefaultUpdateTableRequest => new("Updated Table Name");

    public static UpdateColumnRequest DefaultUpdateColumnRequest => new("Updated Column Name", CustomDataType.Int, 1);
}
