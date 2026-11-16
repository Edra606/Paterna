using PharmaKos.Domain.Entities;

namespace PharmaKos.Application.Abstractions;

public interface IReportRepository : IRepository<Report>
{
    Task<IReadOnlyList<Report>> ListByCustomerAsync(int customerId);
}
