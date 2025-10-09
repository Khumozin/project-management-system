namespace PMS.ProjectService.Domain.Common;

public class BaseDomainEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}