namespace Multitool.Application.Models.Table;

public record CreateTableRequest(
    string Name,
    CreateColumnRequest Column
);
