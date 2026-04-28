using AutoMapper;
using JuniorFootball.Application.DTOs.Training;
using JuniorFootball.Domain.Entities;
using Shared.DTOs.Drill;

public class TrainingMappingProfile : Profile
{
    public TrainingMappingProfile()
    {
        CreateMap<Drill, DrillDto>();
        CreateMap<TrainingSession, TrainingSessionDto>();
        CreateMap<CreateTrainingSessionRequest, TrainingSession>();
        CreateMap<CreateDrillRequest, Drill>();
    }
}