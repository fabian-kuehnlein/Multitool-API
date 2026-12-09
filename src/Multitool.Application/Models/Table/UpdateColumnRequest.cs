using Multitool.Domain.Enums;

namespace Multitool.Application.Models.Table;

public record UpdateColumnRequest(
    string Name,
    CustomDataType DataType,
    int ColOrder
);
