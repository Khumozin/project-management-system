using MediatR;
using Microsoft.AspNetCore.Mvc;
using PMS.ProjectService.Application.DTOs;
using PMS.ProjectService.Application.Features.Commands.Requests;
using PMS.ProjectService.Application.Features.Queries.Requests;

namespace PMS.ProjectService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var projects = await _mediator.Send(new GetProjectListRequest());
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var project = await _mediator.Send(new GetProjectDetailRequest { Id = id });
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] CreateProjectDTO projectDto)
    {
        var command = new CreateProjectCommand { CreateProjectDto = projectDto };
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Put(Guid id, [FromBody] UpdateProjectDTO projectDto)
    {
        var command = new UpdateProjectCommand { UpdateProjectDto = projectDto,  Id = id };
        await _mediator.Send(command);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var command = new DeleteProjectCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }
}