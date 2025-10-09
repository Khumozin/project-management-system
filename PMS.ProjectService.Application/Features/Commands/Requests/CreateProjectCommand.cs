using MediatR;
using PMS.ProjectService.Application.DTOs;
using PMS.ProjectService.Application.Responses;

namespace PMS.ProjectService.Application.Features.Commands.Requests;

public class CreateProjectCommand : IRequest<BaseCommandResponse>
{
    public CreateProjectDTO CreateProjectDto { get; set; }
}