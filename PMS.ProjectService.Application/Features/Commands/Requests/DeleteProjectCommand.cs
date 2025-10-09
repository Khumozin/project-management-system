using MediatR;

namespace PMS.ProjectService.Application.Features.Commands.Requests;

public class DeleteProjectCommand : IRequest
{
    public Guid Id { get; set; }
}