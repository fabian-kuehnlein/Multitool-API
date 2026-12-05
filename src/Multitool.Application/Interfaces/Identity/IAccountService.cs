using Multitool.Application.Models.Identity;

namespace Multitool.Application.Interfaces.Identity;

public interface IAccountService
{
    Task VerifyAccountCredentialsAsync(VerifyAccountCredentialsRequest request);
    Task<string> SetupAccountCredentialsAsync(SetupAccountCredentialsRequest request);
    Task<string> ChangeAccountCredentialsAsync(ChangeAccountCredentialsRequest request);
}
