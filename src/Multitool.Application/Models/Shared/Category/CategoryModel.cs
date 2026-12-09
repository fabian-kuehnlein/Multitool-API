using Multitool.Domain.Enums;

namespace Multitool.Application.Models.Shared;

public record CategoryModel
(
    int Id,
    string Name,
    string Color,
    List<AppModule> ApplicableModules,
    bool IsDeleted
);
