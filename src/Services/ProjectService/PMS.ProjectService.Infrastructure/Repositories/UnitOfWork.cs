using PMS.ProjectService.Application.Contracts.Infrastructure;

namespace PMS.ProjectService.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProjectServiceDbContext _context;
    private IProjectRepository _projectRepository;

    public UnitOfWork(ProjectServiceDbContext context, IProjectRepository projectRepository)
    {
        _context = context;
        _projectRepository = projectRepository;
    }

    public IProjectRepository ProjectRepository =>
        _projectRepository ??= new ProjectRepository(_context);

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    public async Task Save()
    {
        await _context.SaveChangesAsync();
    }
}