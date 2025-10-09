using Microsoft.EntityFrameworkCore;
using PMS.ProjectService.Application.Contracts.Infrastructure;
using PMS.ProjectService.Domain;

namespace PMS.ProjectService.Infrastructure.Repositories;

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    private readonly ProjectServiceDbContext _context;

    public ProjectRepository(ProjectServiceDbContext context) : base(context)
    {
        _context = context;
    }
}