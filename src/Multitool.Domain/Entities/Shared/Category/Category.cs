using Multitool.Domain.Contracts;
using Multitool.Domain.Enums;

namespace Multitool.Domain.Entities.Shared;

public class Category : IUserEntity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Name { get; set; }
    public required string Color { get; set; }
    public List<AppModule> ApplicableModules { get; set; } = [];
    public bool IsDeleted { get; set; }
}
