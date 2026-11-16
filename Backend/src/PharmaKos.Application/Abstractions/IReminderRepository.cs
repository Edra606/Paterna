using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IReminderRepository : IRepository<Reminder>
{
    Task<IReadOnlyList<Reminder>> ListByCustomerAsync(int customerId);
}
