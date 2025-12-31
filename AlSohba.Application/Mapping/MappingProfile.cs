using AlSohba.Application.DTOs.Cases;
using AlSohba.Application.DTOs.Donators;
using AlSohba.Application.DTOs.Projects;
using AlSohba.Application.DTOs.Volunteers;
using AlSohba.Domain.Entities;
using AutoMapper;
using System.Linq;

namespace AlSohba.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Volunteer
            CreateMap<Volunteer, VolunteerDto>();
            CreateMap<CreateVolunteerDto, Volunteer>();
            CreateMap<UpdateVolunteerDto, Volunteer>();

            // Donator
            CreateMap<Donator, DonatorDto>();
            CreateMap<CreateDonatorDto, Donator>();
            CreateMap<UpdateDonatorDto, Donator>();

            // Project
            CreateMap<Project, ProjectDto>();
            CreateMap<CreateProjectDto, Project>();
            CreateMap<UpdateProjectDto, Project>();

            // Case
            CreateMap<Case, CaseDto>()
                .ForMember(dest => dest.DonatorIds,
                    opt => opt.MapFrom(src => src.CaseDonators.Select(x => x.DonatorId)));

            CreateMap<CreateCaseDto, Case>();
            CreateMap<UpdateCaseDto, Case>();
        }
    }
}
