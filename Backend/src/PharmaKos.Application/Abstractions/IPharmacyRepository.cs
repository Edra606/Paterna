using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IPharmacyRepository : IRepository<Pharmacy>
{
    Task<Pharmacy?> FindByOwnerAsync(int userId);
}
