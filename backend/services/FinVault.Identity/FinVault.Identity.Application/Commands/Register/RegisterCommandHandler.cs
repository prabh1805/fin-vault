using FinVault.Identity.Application.DTOs;
using FinVault.Identity.Application.Interfaces;
using FinVault.Identity.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Identity.Application.Commands.Register;

public class RegisterCommandHandler(IIdentityDbContext db, IJwtTokenGenerator jwt) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var exists = await db.Users.AnyAsync(u => u.Email == request.Email, cancellationToken);
        if (exists)
            throw new InvalidOperationException("Email already registered.");

        var user = new User
        {
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = "Customer"
        };

        db.Users.Add(user);

        var refreshToken = jwt.GenerateRefreshToken(user.Id);
        db.RefreshTokens.Add(refreshToken);

        await db.SaveChangesAsync(cancellationToken);

        var accessToken = jwt.GenerateAccessToken(user);

        return new AuthResponse(
            accessToken,
            refreshToken.Token,
            refreshToken.ExpiresAt,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role));
    }
}
