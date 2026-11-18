using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class UserRepository(PharmaKosDbContext context) : Repository<User>(context), IUserRepository
{
    protected override IQueryable<User> Query => Context.Set<User>()
        .Include(user => user.UserRoles)
        .ThenInclude(userRole => userRole.Role);

    protected override Expression<Func<User, int>> Id => user => user.UserId;

    public Task<User?> FindByEmailAsync(string email) =>
        Query.FirstOrDefaultAsync(user => user.Email == email);
}
