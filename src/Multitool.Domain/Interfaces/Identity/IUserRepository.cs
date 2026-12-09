using Multitool.Domain.Entities.Identity;

namespace Multitool.Domain.Interfaces.Identity;

public interface IUserRepository
{
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<List<User>> GetUsersAsync();
    Task<int> CreateUserAsync(User user);
    Task UpdateUserAsync(User user);
}
