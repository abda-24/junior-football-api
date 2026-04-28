using AutoMapper;
using JuniorFootball.Application.DTOs.Profile;
using JuniorFootball.Domain.Entities;
using JuniorFootball.Domain.Enums;

namespace JuniorFootball.Application.Mappings;

public class UserProfileMappingProfile : Profile
{
    public UserProfileMappingProfile()
    {
        CreateMap<ApplicationUser, UserProfileResponse>()
            .ForMember(
                dest => dest.PlayingPosition,
                opt => opt.MapFrom(
                    src => src.PlayingPosition.ToString()
                ))
            .ForMember(dest => dest.Achievements, opt => opt.Ignore())
            .ForMember(dest => dest.Posts, opt => opt.Ignore());

        CreateMap<UpdateProfileRequest, ApplicationUser>()
            .ForMember(
                dest => dest.PlayingPosition,
                opt => opt.MapFrom(
                    src => (PlayingPosition)src.PlayingPosition
                ))
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.ProfilePictureUrl, opt => opt.Ignore());
    }
}