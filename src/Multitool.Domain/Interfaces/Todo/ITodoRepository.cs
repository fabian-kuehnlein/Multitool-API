using TodoEntity = Multitool.Domain.Entities.Todo.Todo;

namespace Multitool.Domain.Interfaces.Todo;

public interface ITodoRepository
{
    Task<List<TodoEntity>> GetTodosAsync();
    Task<TodoEntity?> GetByIdAsync(int id);
    Task<int> CreateTodoAsync(TodoEntity todo);
    Task UpdateTodoAsync(TodoEntity todo);
    Task DeleteTodoAsync(TodoEntity todo);
    Task<List<TodoEntity>> GetTodosWithDueDateInRangeAsync(DateTime start, DateTime end);
    Task<List<TodoEntity>> GetTodosOlderThanAsync(DateTime date);
}