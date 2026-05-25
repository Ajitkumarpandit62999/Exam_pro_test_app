using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Repositories.Interfaces;

namespace TCSOnlineExamPortal.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _db;

    public Repository(ApplicationDbContext db)
    {
        _db = db;
    }

    public IQueryable<T> Query() => _db.Set<T>().AsQueryable();

    public Task<T?> GetByIdAsync(int id) => _db.Set<T>().FindAsync(id).AsTask();

    public Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null)
    {
        var query = _db.Set<T>().AsQueryable();
        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        return query.ToListAsync();
    }

    public async Task AddAsync(T entity) => await _db.Set<T>().AddAsync(entity);

    public void Update(T entity) => _db.Set<T>().Update(entity);

    public void Delete(T entity) => _db.Set<T>().Remove(entity);

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
