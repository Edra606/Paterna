using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IUserRepository : IRepository<User>
{
    Task<User?> FindByEmailAsync(string email);
}
