using Multitool.Application.Models.Shared;

namespace Multitool.Application.Interfaces.Shared;

public interface ICategoryService
{
    Task<List<CategoryModel>> GetCategoriesAsync();
    Task<int> CreateCategoryAsync(CreateCategoryRequest request);
    Task UpdateCategoryAsync(int id, UpdateCategoryRequest request);
    Task DeleteCategoryAsync(int id);
}
