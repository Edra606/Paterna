using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class RoleRepository(PharmaKosDbContext context) : IRoleRepository
{
    public Task<Role?> FindByNameAsync(string roleName) =>
        context.Roles.FirstOrDefaultAsync(role => role.RoleName == roleName);
}
