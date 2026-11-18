using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class PharmacyRepository(PharmaKosDbContext context) : Repository<Pharmacy>(context), IPharmacyRepository
{
    protected override Expression<Func<Pharmacy, int>> Id => pharmacy => pharmacy.LicenseId;

    public Task<Pharmacy?> FindByOwnerAsync(int userId) =>
        Query.FirstOrDefaultAsync(pharmacy => pharmacy.UserId == userId);
}
