using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IBranchRepository : IRepository<Branch>
{
    Task<IReadOnlyList<Branch>> ListByPharmacyAsync(int pharmacyId);
}
