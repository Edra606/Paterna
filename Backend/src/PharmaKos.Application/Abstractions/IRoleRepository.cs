using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IRoleRepository
{
    Task<Role?> FindByNameAsync(string roleName);
}
