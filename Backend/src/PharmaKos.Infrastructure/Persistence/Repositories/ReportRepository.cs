using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class ReportRepository(PharmaKosDbContext context) : Repository<Report>(context), IReportRepository
{
    protected override IQueryable<Report> Query => Context.Set<Report>()
        .Include(report => report.Medicine)
        .Include(report => report.Customer)
        .ThenInclude(customer => customer.User);

    protected override Expression<Func<Report, int>> Id => report => report.Id;

    public Task<IReadOnlyList<Report>> ListByCustomerAsync(int customerId) =>
        ListAsync(report => report.CustomerId == customerId);
}
