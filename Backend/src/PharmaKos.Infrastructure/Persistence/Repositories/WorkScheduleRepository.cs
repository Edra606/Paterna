using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class WorkScheduleRepository(PharmaKosDbContext context) : Repository<WorkSchedule>(context), IWorkScheduleRepository
{
    protected override IQueryable<WorkSchedule> Query => Context.Set<WorkSchedule>()
        .Include(workSchedule => workSchedule.Branch);

    protected override Expression<Func<WorkSchedule, int>> Id => workSchedule => workSchedule.ScheduleId;

    public Task<IReadOnlyList<WorkSchedule>> ListByPharmacyAsync(int pharmacyId) =>
        ListAsync(workSchedule => workSchedule.Branch.PharmacyId == pharmacyId);

    public Task<IReadOnlyList<WorkSchedule>> ListByBranchAsync(int branchId) =>
        ListAsync(workSchedule => workSchedule.BranchId == branchId);
}
