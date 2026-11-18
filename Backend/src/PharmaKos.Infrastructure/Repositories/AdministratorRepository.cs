using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class AdministratorRepository(PharmaKosDbContext context)
    : Repository<Administrator>(context), IAdministratorRepository
{
    protected override IQueryable<Administrator> Query => Context.Set<Administrator>()
        .Include(administrator => administrator.User)
        .ThenInclude(user => user.UserRoles)
        .ThenInclude(userRole => userRole.Role);

    protected override Expression<Func<Administrator, int>> Id => administrator => administrator.AdministratorId;

    public Task<Administrator?> FindByUserIdAsync(int userId) =>
        Query.FirstOrDefaultAsync(administrator => administrator.UserId == userId);
}
