using Multitool.Application.Interfaces.Kanban;
using Multitool.Application.Models.Kanban;
using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Kanban;
using Multitool.Domain.Enums;
using Multitool.Domain.Exceptions;
using Multitool.Domain.Interfaces.Kanban;
using Multitool.Domain.Interfaces.Shared;

namespace Multitool.Application.Services.Kanban;

public sealed class KanbanCategoryService(
    IBoardRepository boardRepository,
    ICategoryRepository categoryRepository,
    IBoardAccessService boardAccessService) : IKanbanCategoryService
{
    public async Task<List<Category>> ValidateBoardCategoriesAsync(long boardId, IReadOnlyList<int> categoryIds)
    {
        await boardAccessService.EnsureAccessAsync(BoardAccess.Member, boardId);

        var allowed = await boardRepository.GetBoardCategoriesForValidationAsync(boardId);
        var categories = new List<Category>();

        foreach (var categoryId in categoryIds.Distinct())
        {
            var category = allowed.FirstOrDefault(c => c.Id == categoryId);
            if (category is null)
            {
                throw new CategoryNotAvailableForModuleException(
                    $"Category with ID {categoryId} is not available for board {boardId}.");
            }

            categories.Add(category);
        }

        return categories;
    }

    public async Task SetBoardCategoriesAsync(long boardId, SetBoardCategoriesRequest request)
    {
        await boardAccessService.EnsureAccessAsync(BoardAccess.Owner, boardId);

        var board = await GetBoardForOperationAsync(boardId);
        var availableCategories = await categoryRepository.GetKanbanCategoriesForOwnerAsync(board.OwnerId);
        var categories = new List<Category>();

        foreach (var categoryId in request.CategoryIds.Distinct())
        {
            var category = availableCategories.FirstOrDefault(c => c.Id == categoryId);
            if (category is null)
            {
                throw new CategoryNotAvailableForModuleException(
                    $"Category with ID {categoryId} is not available for the kanban module.");
            }

            categories.Add(category);
        }

        await boardRepository.SetBoardCategoriesAsync(board, categories);
    }

    private async Task<Board> GetBoardForOperationAsync(long boardId)
    {
        // The board is loaded with its tracked whitelist because Set mutates the skip navigation.
        var board = await boardRepository.GetBoardForAccessCheckAsync(boardId);
        if (board is null)
        {
            throw new NotFoundException($"Board with ID {boardId} not found.");
        }

        return board;
    }
}
