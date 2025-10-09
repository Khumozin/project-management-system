using Microsoft.EntityFrameworkCore;
using PMS.ProjectService.Application.Contracts.Infrastructure;

namespace PMS.ProjectService.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly ProjectServiceDbContext _context;

    public GenericRepository(ProjectServiceDbContext context)
    {
        _context = context;
    }

    public async Task<T> Get(Guid id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IReadOnlyList<T>> GetAll()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<T> Add(T entity)
    {
        await _context.AddAsync(entity);
        return entity;
    }

    public async Task Update(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
    }

    public async Task Delete(T entity)
    {
        _context.Set<T>().Remove(entity);
    }

    public async Task<bool> Exists(Guid id)
    {
        var entity = await Get(id);
        return entity != null;
    }
}