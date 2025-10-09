using AutoMapper;
using MediatR;
using PMS.ProjectService.Application.Contracts.Infrastructure;
using PMS.ProjectService.Application.DTOs;
using PMS.ProjectService.Application.Features.Queries.Requests;

namespace PMS.ProjectService.Application.Features.Queries.Handlers;

public class GetProjectListRequestHandler : IRequestHandler<GetProjectListRequest, List<ProjectDTO>>
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;
    
    public GetProjectListRequestHandler(IProjectRepository projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }
    
    public async Task<List<ProjectDTO>> Handle(GetProjectListRequest request, CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.GetAll();
        return _mapper.Map<List<ProjectDTO>>(projects);
    }
}