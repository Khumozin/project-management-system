using MediatR;
using PMS.ProjectService.Application.DTOs;

namespace PMS.ProjectService.Application.Features.Commands.Requests;

public class UpdateProjectCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public UpdateProjectDTO UpdateProjectDto { get; set; }
}