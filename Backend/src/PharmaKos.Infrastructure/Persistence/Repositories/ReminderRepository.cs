using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class ReminderRepository(PharmaKosDbContext context) : Repository<Reminder>(context), IReminderRepository
{
    protected override IQueryable<Reminder> Query => Context.Set<Reminder>()
        .Include(reminder => reminder.Medicine)
        .Include(reminder => reminder.Customer)
        .ThenInclude(customer => customer.User);

    protected override Expression<Func<Reminder, int>> Id => reminder => reminder.Id;

    public Task<IReadOnlyList<Reminder>> ListByCustomerAsync(int customerId) =>
        ListAsync(reminder => reminder.CustomerId == customerId);
}
