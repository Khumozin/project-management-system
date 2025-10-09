using FluentValidation;
using PMS.ProjectService.Application.Contracts.Infrastructure;

namespace PMS.ProjectService.Application.DTOs.Validators;

public class CreateProjectDTOValidator : AbstractValidator<CreateProjectDTO>
{
    private readonly IProjectRepository _projectRepository;

    public CreateProjectDTOValidator(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
        
        Include(new IProjectDTOValidator(_projectRepository));
    }
}