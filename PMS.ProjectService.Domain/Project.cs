using PMS.ProjectService.Domain.Common;

namespace PMS.ProjectService.Domain;

public class Project : BaseDomainEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
}