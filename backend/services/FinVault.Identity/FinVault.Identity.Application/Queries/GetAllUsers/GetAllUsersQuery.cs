using FinVault.Identity.Application.DTOs;
using MediatR;

namespace FinVault.Identity.Application.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<List<UserDto>>;
