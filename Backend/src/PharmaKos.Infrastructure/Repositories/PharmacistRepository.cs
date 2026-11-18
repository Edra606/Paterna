using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class PharmacistRepository(PharmaKosDbContext context) : Repository<Pharmacist>(context), IPharmacistRepository
{
    protected override IQueryable<Pharmacist> Query => Context.Set<Pharmacist>()
        .Include(pharmacist => pharmacist.Branch)
        .Include(pharmacist => pharmacist.User)
        .ThenInclude(user => user.UserRoles)
        .ThenInclude(userRole => userRole.Role);

    protected override Expression<Func<Pharmacist, int>> Id => pharmacist => pharmacist.PharmacistId;

    public Task<Pharmacist?> FindByUserIdAsync(int userId) =>
        Query.FirstOrDefaultAsync(pharmacist => pharmacist.UserId == userId);

    public Task<IReadOnlyList<Pharmacist>> ListForPharmacyAsync(int pharmacyId) =>
        ListAsync(pharmacist => pharmacist.Branch == null || pharmacist.Branch.PharmacyId == pharmacyId);
}
