using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class CustomerRepository(PharmaKosDbContext context) : Repository<Customer>(context), ICustomerRepository
{
    protected override IQueryable<Customer> Query => Context.Set<Customer>()
        .Include(customer => customer.User)
        .ThenInclude(user => user.UserRoles)
        .ThenInclude(userRole => userRole.Role);

    protected override Expression<Func<Customer, int>> Id => customer => customer.CustomerId;

    public Task<Customer?> FindByUserIdAsync(int userId) =>
        Query.FirstOrDefaultAsync(customer => customer.UserId == userId);
}
