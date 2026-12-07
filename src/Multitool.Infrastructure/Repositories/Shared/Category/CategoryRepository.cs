using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Enums;
using Multitool.Domain.Interfaces.Shared;
using Multitool.Infrastructure.Data;

namespace Multitool.Infrastructure.Repositories.Shared;

public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Category>> GetCategoriesAsync()
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    public async Task<int> CreateCategoryAsync(Category category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();

        return category.Id;
    }

    public async Task UpdateCategoryAsync(Category category)
    {
        db.Categories.Update(category);
        await db.SaveChangesAsync();
    }

    public async Task<List<Category>> GetKanbanCategoriesForOwnerAsync(int ownerId)
    {
        // IgnoreQueryFilters is required to read another user's categories (board owner);
        // results must remain tracked for later use in card category joins.
        var categories = await db.Categories
            .IgnoreQueryFilters()
            .Where(c => c.UserId == ownerId && !c.IsDeleted)
            .ToListAsync();

        return categories
            .Where(c => c.ApplicableModules.Count == 0 || c.ApplicableModules.Contains(AppModule.Kanban))
            .ToList();
    }
}
