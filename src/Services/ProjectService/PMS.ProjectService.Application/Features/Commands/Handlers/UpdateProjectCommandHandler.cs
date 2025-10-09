using AutoMapper;
using MediatR;
using PMS.ProjectService.Application.Contracts.Infrastructure;
using PMS.ProjectService.Application.DTOs.Validators;
using PMS.ProjectService.Application.Exceptions;
using PMS.ProjectService.Application.Features.Commands.Requests;
using PMS.ProjectService.Domain;

namespace PMS.ProjectService.Application.Features.Commands.Handlers;

public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    
    public async Task<Unit> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.ProjectRepository.Get(request.Id);
        
        if (project is null)
                throw new NotFoundException(nameof(Project), request.Id);
        
        var validator = new UpdateProjectDTOValidator(_unitOfWork.ProjectRepository);
        var validationResult = await validator.ValidateAsync(request.UpdateProjectDto, cancellationToken);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult);
        
        _mapper.Map(request.UpdateProjectDto, project);
        
        await _unitOfWork.ProjectRepository.Update(project);
        await _unitOfWork.Save();
        return Unit.Value;
    }
}