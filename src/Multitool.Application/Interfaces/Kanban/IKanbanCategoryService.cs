using Multitool.Application.Models.Kanban;
using Multitool.Domain.Entities.Shared;

namespace Multitool.Application.Interfaces.Kanban;

/// <summary>
/// Handles the per-board category whitelist for Kanban. The whitelist is part of the board detail read model;
/// members can validate card category ids against it, while changing it is reserved for the board owner.
/// </summary>
public interface IKanbanCategoryService
{
    /// <summary>
    /// Resolves client-supplied category ids against the board whitelist and returns the tracked categories.
    /// Throws when an id is outside the whitelist.
    /// </summary>
    Task<List<Category>> ValidateBoardCategoriesAsync(long boardId, IReadOnlyList<int> categoryIds);

    /// <summary>Replaces the board whitelist with the requested target categories. Owner only.</summary>
    Task SetBoardCategoriesAsync(long boardId, SetBoardCategoriesRequest request);
}
