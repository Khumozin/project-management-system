using MediatR;
using PMS.ProjectService.Application.DTOs;
using PMS.ProjectService.Domain;

namespace PMS.ProjectService.Application.Features.Queries.Requests;

public class GetProjectDetailRequest : IRequest<ProjectDTO>
{
    public Guid Id { get; set; }
}