using Microsoft.EntityFrameworkCore;
using Multitool.Domain.Interfaces.Todo;
using Multitool.Infrastructure.Data;
using TodoEntity = Multitool.Domain.Entities.Todo.Todo;

namespace Multitool.Infrastructure.Repositories.Todo;

public class TodoRepository(AppDbContext db) : ITodoRepository
{
    public async Task<List<TodoEntity>> GetTodosAsync()
    {
        return await db.Todos
            .AsNoTracking()
            .OrderBy(t => t.IsDone)
            .ThenBy(t => t.DueDate == null)
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.Priority)
            .ThenByDescending(t => t.CreationDateTime)
            .ToListAsync();
    }

    public async Task<TodoEntity?> GetByIdAsync(int id)
    {
        return await db.Todos.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<int> CreateTodoAsync(TodoEntity todo)
    {
        await db.Todos.AddAsync(todo);
        await db.SaveChangesAsync();

        return todo.Id;
    }

    public async Task UpdateTodoAsync(TodoEntity todo)
    {
        db.Todos.Update(todo);
        await db.SaveChangesAsync();
    }

    public async Task DeleteTodoAsync(TodoEntity todo)
    {
        db.Todos.Remove(todo);
        await db.SaveChangesAsync();
    }

    public async Task<List<TodoEntity>> GetTodosWithDueDateInRangeAsync(DateTime start, DateTime end)
        => await db.Todos
            .Where(t => t.DueDate != null &&
                        t.DueDate >= start &&
                        t.DueDate <= end &&
                        t.IsDone == false)
            .ToListAsync();

    // Maintenance query of the cleanup cron job: intentionally spans all users.
    public async Task<List<TodoEntity>> GetTodosOlderThanAsync(DateTime date)
        => await db.Todos
            .IgnoreQueryFilters()
            .Where(t => t.CompletedDateTime < date)
            .ToListAsync();
}
