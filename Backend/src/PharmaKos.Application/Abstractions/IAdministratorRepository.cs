using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IAdministratorRepository : IRepository<Administrator>
{
    Task<Administrator?> FindByUserIdAsync(int userId);
}
