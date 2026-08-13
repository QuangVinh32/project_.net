using Microsoft.EntityFrameworkCore;
using Project3.Model.Entity;
using Project3.Persistence;
using Project3.Specification;

namespace Project3.Repository.Class;

public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext Context = context;
    protected readonly DbSet<T> DbSet = context.Set<T>();

    public async Task<T?> GetByIdAsync(int id) => await DbSet.FindAsync(id);

    public async Task<List<T>> GetAllAsync() =>
        await DbSet.AsNoTracking().OrderBy(x => x.Id).ToListAsync();

    public async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification) =>
        await ApplySpecification(specification).FirstOrDefaultAsync();

    public async Task<List<T>> ListAsync(ISpecification<T> specification) =>
        await ApplySpecification(specification).ToListAsync();

    public async Task<int> CountAsync(ISpecification<T> specification)
    {
        var query = DbSet.AsQueryable();
        if (specification.Criteria is not null)
        {
            query = query.Where(specification.Criteria);
        }

        return await query.CountAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await DbSet.AddAsync(entity);
        return entity;
    }

    public void Update(T entity) => DbSet.Update(entity);

    public void Delete(T entity) => DbSet.Remove(entity);

    public Task<int> SaveChangesAsync() => Context.SaveChangesAsync();

    private IQueryable<T> ApplySpecification(ISpecification<T> specification) =>
        SpecificationEvaluator<T>.GetQuery(DbSet.AsQueryable(), specification);
}
