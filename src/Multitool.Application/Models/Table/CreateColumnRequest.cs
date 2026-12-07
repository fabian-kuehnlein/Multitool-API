using Multitool.Domain.Enums;

namespace Multitool.Application.Models.Table;

public record CreateColumnRequest(
    string Name,
    CustomDataType DataType,
    int ColOrder
);
