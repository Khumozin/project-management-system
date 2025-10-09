using AutoMapper;
using MediatR;
using PMS.ProjectService.Application.Contracts.Infrastructure;
using PMS.ProjectService.Application.DTOs;
using PMS.ProjectService.Application.Features.Queries.Requests;

namespace PMS.ProjectService.Application.Features.Queries.Handlers;

public class GetProjectDetailRequestHandler : IRequestHandler<GetProjectDetailRequest, ProjectDTO>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;

    public GetProjectDetailRequestHandler(IProjectRepository projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }

    public async Task<ProjectDTO> Handle(GetProjectDetailRequest request, CancellationToken cancellationToken)
    {
        var project = await _projectRepository.Get(request.Id);
        return _mapper.Map<ProjectDTO>(project);
    }
}