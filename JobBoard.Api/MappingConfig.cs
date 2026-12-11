using AutoMapper;
using JobBoard.Application.DTOs.JobVacancy;
using JobBoard.Domain.Entities;

namespace JobBoard.Api;

public class MappingConfig : Profile
{
    public MappingConfig()
    {
        CreateMap<JobVacancy, JobVacancyResponse>().ReverseMap();
    }
}