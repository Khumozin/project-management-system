namespace PMS.ProjectService.Application.DTOs;

public class UpdateProjectDTO: IProjectDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}