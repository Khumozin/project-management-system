using AutoMapper;
using PMS.ProjectService.Application.DTOs;
using PMS.ProjectService.Domain;

namespace PMS.ProjectService.Application.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Project, ProjectDTO>().ReverseMap();
        CreateMap<Project, CreateProjectDTO>().ReverseMap();
        CreateMap<Project, UpdateProjectDTO>().ReverseMap();
    }
}