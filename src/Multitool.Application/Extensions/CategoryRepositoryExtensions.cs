using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Enums;
using Multitool.Domain.Exceptions;
using Multitool.Domain.Interfaces.Shared;

namespace Multitool.Application.Extensions;

internal static class CategoryRepositoryExtensions
{
    public static async Task<Category> GetApplicableCategoryAsync(
        this ICategoryRepository categoryRepository, int categoryId, AppModule module)
    {
        var category = await categoryRepository.GetByIdAsync(categoryId);

        if (category is null)
            throw new NotFoundException($"Category with ID {categoryId} not found.");

        var isApplicableToModule = category.ApplicableModules.Count == 0
            || category.ApplicableModules.Contains(module);

        if (category.IsDeleted || !isApplicableToModule)
            throw new CategoryNotAvailableForModuleException(
                $"Category '{category.Name}' is not available for the {module} module.");

        return category;
    }
}
