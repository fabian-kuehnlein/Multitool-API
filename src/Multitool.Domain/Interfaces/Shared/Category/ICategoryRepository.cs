using Multitool.Domain.Entities.Shared;

namespace Multitool.Domain.Interfaces.Shared;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int id);
    Task<List<Category>> GetCategoriesAsync();
    Task<int> CreateCategoryAsync(Category category);
    Task UpdateCategoryAsync(Category category);
    Task<List<Category>> GetKanbanCategoriesForOwnerAsync(int ownerId);
}
