using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> FindByUserIdAsync(int userId);
}
