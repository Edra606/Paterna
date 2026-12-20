using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class BranchRepository(PharmaKosDbContext context) : Repository<Branch>(context), IBranchRepository
{
    protected override IQueryable<Branch> Query => Context.Set<Branch>()
        .Include(branch => branch.Pharmacy);

    protected override Expression<Func<Branch, int>> Id => branch => branch.BranchId;

    public Task<IReadOnlyList<Branch>> ListByPharmacyAsync(int pharmacyId) =>
        ListAsync(branch => branch.PharmacyId == pharmacyId);
}
