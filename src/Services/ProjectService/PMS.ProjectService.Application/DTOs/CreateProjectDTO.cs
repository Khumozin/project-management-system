namespace PMS.ProjectService.Application.DTOs;

public class CreateProjectDTO : IProjectDTO
{
    public string Name { get; set; }
    public string Description { get; set; }
}