using FinVault.Identity.Application.DTOs;
using MediatR;

namespace FinVault.Identity.Application.Commands.RefreshToken;

public record RefreshTokenCommand(string Token) : IRequest<AuthResponse>;
