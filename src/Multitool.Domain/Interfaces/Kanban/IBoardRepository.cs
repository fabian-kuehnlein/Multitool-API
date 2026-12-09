using Multitool.Domain.Entities.Shared;
using Multitool.Domain.Entities.Identity;
using Multitool.Domain.Entities.Kanban;

namespace Multitool.Domain.Interfaces.Kanban;

public interface IBoardRepository
{
    Task<List<Board>> GetBoardOverviewAsync(int userId);
    Task<Board?> GetBoardWithDetailsAsync(long boardId, int userId);
    Task<Board?> GetBoardForAccessCheckAsync(long boardId);
    Task<Board?> GetBoardByIdAsync(long boardId);
    Task<List<Category>> GetBoardCategoriesForValidationAsync(long boardId);
    Task SetBoardCategoriesAsync(Board board, IReadOnlyList<Category> categories);
    Task<long> CreateBoardAsync(Board board);
    Task UpdateBoardAsync(Board board);
    Task DeleteBoardAsync(Board board);
    Task<BoardColumn?> GetColumnByIdAsync(long columnId);
    Task<long> CreateColumnAsync(BoardColumn column);
    Task UpdateColumnAsync(BoardColumn column);
    Task<bool> UpdateColumnOrderAsync(long boardId, IReadOnlyDictionary<long, int> positions);
    Task DeleteColumnAsync(BoardColumn column);
    Task AddBoardMemberAsync(Board board, User user);
    Task RemoveBoardMemberAsync(Board board, User user);
}
