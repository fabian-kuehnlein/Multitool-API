using Multitool.Domain.Enums;

namespace Multitool.Application.Models.Shared;

public record CreateCategoryRequest
(
    string Name,
    string Color,
    List<AppModule> ApplicableModules
);
