using FinVault.Identity.Application.DTOs;
using MediatR;

namespace FinVault.Identity.Application.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
