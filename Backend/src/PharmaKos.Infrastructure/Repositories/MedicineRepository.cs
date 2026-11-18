using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class MedicineRepository(PharmaKosDbContext context) : Repository<Medicine>(context), IMedicineRepository
{
    protected override IQueryable<Medicine> Query => Context.Set<Medicine>()
        .Include(medicine => medicine.Category);

    protected override Expression<Func<Medicine, int>> Id => medicine => medicine.MedicineId;
}
