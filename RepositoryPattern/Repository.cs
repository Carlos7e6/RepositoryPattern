using Microsoft.EntityFrameworkCore;
using RepositoryPattern.Interfaces;

namespace RepositoryPattern;

public class Repository<T, TContext> : IRepository<T>
    where T : class
    where TContext : DbContext
{
    // 1. El contexto ahora es de nivel de clase y "protected" para 
    // que tu DataService pueda acceder a él si lo necesita.
    protected readonly TContext _context;

    // 2. El repositorio ya NO usa la Factory, recibe el contexto vivo.
    public Repository(TContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        // Usamos el contexto de la clase. No lo encerramos en un "using"
        return await _context.Set<T>().ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        // NO guardamos.
    }

    // 3. Update y Delete ya no necesitan ser "async" porque al quitar
    // SaveChanges, ya no hacen ninguna operación de red/I-O.
    public void Update(T entity)
    {
        _context.Set<T>().Update(entity);
    }

    public void Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
    }

    public async Task DeleteByIdAsync(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
            // También quitamos el SaveChanges que se te quedó aquí
        }
    }

    public async Task<TResult> ExecuteQueryAsync<TResult>(
          Func<IQueryable<T>, Task<TResult>> queryBlock)
    {
        var dbSet = _context.Set<T>().AsNoTracking();
        return await queryBlock(dbSet);
    }
}