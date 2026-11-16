using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IPharmacistRepository : IRepository<Pharmacist>
{
    Task<Pharmacist?> FindByUserIdAsync(int userId);

    /// <summary>Pharmacists in the branches of this pharmacy, plus those without a branch yet.</summary>
    Task<IReadOnlyList<Pharmacist>> ListForPharmacyAsync(int pharmacyId);
}
