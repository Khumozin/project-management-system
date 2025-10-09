using AutoMapper;
using MediatR;
using PMS.ProjectService.Application.Contracts.Infrastructure;
using PMS.ProjectService.Application.Exceptions;
using PMS.ProjectService.Application.Features.Commands.Requests;
using PMS.ProjectService.Domain;

namespace PMS.ProjectService.Application.Features.Commands.Handlers;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public DeleteProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await _unitOfWork.ProjectRepository.Get(request.Id);

        if (project is null)
            throw new NotFoundException(nameof(Project), request.Id);

        await _unitOfWork.ProjectRepository.Delete(project);
        await _unitOfWork.Save();

        return;
    }
}