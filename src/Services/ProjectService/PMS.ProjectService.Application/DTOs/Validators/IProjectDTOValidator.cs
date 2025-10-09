using FluentValidation;
using PMS.ProjectService.Application.Contracts.Infrastructure;

namespace PMS.ProjectService.Application.DTOs.Validators;

public class IProjectDTOValidator : AbstractValidator<IProjectDTO>
{
    private readonly IProjectRepository _projectRepository;

    public IProjectDTOValidator(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;

        RuleFor(p => p.Name)
            .NotEmpty()
            .WithMessage("{PropertyName} is required.")
            .NotNull()
            .MaximumLength(50)
            .WithMessage("{PropertyName} must not exceed 50 characters.");
        
        RuleFor(p => p.Description)
            .NotEmpty()
            .WithMessage("{PropertyName} is required.")
            .NotNull()
            .MaximumLength(100)
            .WithMessage("{PropertyName} must not exceed 100 characters.");
    }
}