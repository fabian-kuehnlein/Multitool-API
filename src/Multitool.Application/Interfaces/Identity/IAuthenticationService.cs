namespace Multitool.Application.Interfaces.Identity;

public interface IAuthenticationService
{
    Task<string> LoginAsync(string username, string password);
}
