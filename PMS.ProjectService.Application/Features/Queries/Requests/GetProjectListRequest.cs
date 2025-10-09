using MediatR;
using PMS.ProjectService.Application.DTOs;

namespace PMS.ProjectService.Application.Features.Queries.Requests;

public class GetProjectListRequest : IRequest<List<ProjectDTO>>
{
}