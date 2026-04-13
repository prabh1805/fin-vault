using FinVault.Identity.Application.DTOs;
using MediatR;

namespace FinVault.Identity.Application.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName) : IRequest<AuthResponse>;
