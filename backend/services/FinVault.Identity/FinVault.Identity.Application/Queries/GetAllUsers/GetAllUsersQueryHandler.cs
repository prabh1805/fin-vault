using FinVault.Identity.Application.DTOs;
using FinVault.Identity.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace FinVault.Identity.Application.Queries.GetAllUsers;

public class GetAllUsersQueryHandler(IIdentityDbContext db) : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        return await db.Users
            .Select(u => new UserDto(u.Id, u.Email, u.FirstName, u.LastName, u.Role))
            .ToListAsync(cancellationToken);
    }
}
