using System.Linq.Expressions;
using PharmaKos.Application.Abstractions;
using PharmaKos.Domain.Entities;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public class CategoryRepository(PharmaKosDbContext context) : Repository<Category>(context), ICategoryRepository
{
    protected override Expression<Func<Category, int>> Id => category => category.Id;
}
