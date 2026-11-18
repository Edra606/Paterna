
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PharmaKos.Application.Abstractions;

namespace PharmaKos.Infrastructure.Persistence.Repositories;

public abstract class Repository<TEntity>(PharmaKosDbContext context) : IRepository<TEntity>
    where TEntity : class
{
    protected PharmaKosDbContext Context { get; } = context;

    protected virtual IQueryable<TEntity> Query => Context.Set<TEntity>();

    protected abstract Expression<Func<TEntity, int>> Id { get; }

    public async Task<IReadOnlyList<TEntity>> ListAsync() =>
        await Query.OrderBy(Id).ToListAsync();

 public Task<TEntity?> FindByIdAsync(int id)
{
    var idExpression = Id;
    var parameter = idExpression.Parameters[0];

    var body = Expression.Equal(
        idExpression.Body,
        Expression.Constant(id)
    );

    var predicate = Expression.Lambda<Func<TEntity, bool>>(
        body,
        parameter
    );

    return Query.FirstOrDefaultAsync(predicate);
}

    public void Add(TEntity entity) => Context.Set<TEntity>().Add(entity);

    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);

    protected async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> filter) =>
        await Query.Where(filter).OrderBy(Id).ToListAsync();
}
