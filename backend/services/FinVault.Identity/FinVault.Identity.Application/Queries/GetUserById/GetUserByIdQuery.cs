using FinVault.Identity.Application.DTOs;
using MediatR;

namespace FinVault.Identity.Application.Queries.GetUserById;

public record GetUserByIdQuery(Guid UserId) : IRequest<UserDto>;
