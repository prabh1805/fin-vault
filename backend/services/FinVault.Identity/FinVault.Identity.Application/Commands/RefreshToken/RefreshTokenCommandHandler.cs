using FinVault.Identity.Application.DTOs;
using FinVault.Identity.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Identity.Application.Commands.RefreshToken;

public class RefreshTokenCommandHandler(IIdentityDbContext db, IJwtTokenGenerator jwt) : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var existing = await db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == request.Token, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (!existing.IsActive)
            throw new UnauthorizedAccessException("Refresh token is expired or revoked.");

        existing.RevokedAt = DateTime.UtcNow;

        var newRefreshToken = jwt.GenerateRefreshToken(existing.UserId);
        db.RefreshTokens.Add(newRefreshToken);

        await db.SaveChangesAsync(cancellationToken);

        var accessToken = jwt.GenerateAccessToken(existing.User);

        return new AuthResponse(
            accessToken,
            newRefreshToken.Token,
            newRefreshToken.ExpiresAt,
            new UserDto(existing.User.Id, existing.User.Email, existing.User.FirstName, existing.User.LastName, existing.User.Role));
    }
}
