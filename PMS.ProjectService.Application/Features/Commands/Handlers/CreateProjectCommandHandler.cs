using AutoMapper;
using MediatR;
using PMS.ProjectService.Application.Contracts.Infrastructure;
using PMS.ProjectService.Application.DTOs.Validators;
using PMS.ProjectService.Application.Features.Commands.Requests;
using PMS.ProjectService.Application.Responses;
using PMS.ProjectService.Domain;

namespace PMS.ProjectService.Application.Features.Commands.Handlers;

public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommand, BaseCommandResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<BaseCommandResponse> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseCommandResponse();
        var validator = new CreateProjectDTOValidator(_unitOfWork.ProjectRepository);
        var validationResult = await validator.ValidateAsync(request.CreateProjectDto);

        if (!validationResult.IsValid)
        {
            response.Success = false;
            response.Message = "Failed to create a project";
            response.Errors = validationResult.Errors.Select(q => q.ErrorMessage).ToList();
        }
        else
        {
            var project = _mapper.Map<Project>(request.CreateProjectDto);
            project = await _unitOfWork.ProjectRepository.Add(project);
            await _unitOfWork.Save();

            response.Success = true;
            response.Message = "Project created successfully";
            response.Id = project.Id;
        }

        return response;
    }
}