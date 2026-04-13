using FinVault.Identity.Domain.Entities;

namespace FinVault.Identity.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(Guid userId);
}
