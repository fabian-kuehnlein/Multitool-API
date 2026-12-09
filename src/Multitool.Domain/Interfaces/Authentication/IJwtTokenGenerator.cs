using Multitool.Domain.Entities.Identity;

namespace Multitool.Domain.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}