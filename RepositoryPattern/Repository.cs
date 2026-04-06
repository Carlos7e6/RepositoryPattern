using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Interfaces;

namespace RepositoryPattern;

public class Repository<T, TContext> : IRepository<T> 
    where T : class 
    where TContext : DbContext
{
    private readonly IDbContextFactory<TContext> _factory;

    public Repository(IDbContextFactory<TContext> factory)
    {
        _factory = factory;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        using var context = _factory.CreateDbContext();
        return await context.Set<T>().ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        using var context = _factory.CreateDbContext();
        await context.Set<T>().AddAsync(entity);
        await context.SaveChangesAsync(); // El Save se hace aquí mismo
    }

    public async Task UpdateAsync(T entity)
    {
        // 1. Abrimos el contexto
        using var context = _factory.CreateDbContext();

        // 2. Le decimos al contexto que este objeto ha cambiado
        context.Set<T>().Update(entity);

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(T entity)
    {
        using var context = _factory.CreateDbContext();

        context.Set<T>().Remove(entity);

        await context.SaveChangesAsync();
    }

    public async Task DeleteByIdAsync(int id)
    {
        using var context = _factory.CreateDbContext();
        var entity = await context.Set<T>().FindAsync(id);
        if (entity != null)
        {
            context.Set<T>().Remove(entity);
            await context.SaveChangesAsync();
        }
    }

    public async Task<TResult> ExecuteQueryAsync<TResult>(
          Func<IQueryable<T>, Task<TResult>> queryBlock)
    {
        using var context = _factory.CreateDbContext();
        var dbSet = context.Set<T>().AsNoTracking();

        return await queryBlock(dbSet);
    }
}