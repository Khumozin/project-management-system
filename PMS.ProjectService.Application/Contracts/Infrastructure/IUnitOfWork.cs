namespace PMS.ProjectService.Application.Contracts.Infrastructure;

public interface IUnitOfWork : IDisposable
{
    IProjectRepository ProjectRepository { get; }
    Task Save();
}