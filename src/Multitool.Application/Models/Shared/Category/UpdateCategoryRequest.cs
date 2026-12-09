using Multitool.Domain.Enums;

namespace Multitool.Application.Models.Shared;

public record UpdateCategoryRequest
(
    string Name,
    string Color,
    List<AppModule> ApplicableModules
);
