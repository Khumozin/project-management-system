using FluentValidation;
using PMS.ProjectService.Application.Contracts.Infrastructure;

namespace PMS.ProjectService.Application.DTOs.Validators;

public class UpdateProjectDTOValidator : AbstractValidator<UpdateProjectDTO>
{
    private readonly IProjectRepository _projectRepository;

    public UpdateProjectDTOValidator(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;

        Include(new IProjectDTOValidator(_projectRepository));

        RuleFor(p => p.Id).NotNull().WithMessage("{PropertyName} must be present");
    }
}