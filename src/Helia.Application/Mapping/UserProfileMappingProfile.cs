using AutoMapper;
using Helia.Application.Features.UserProfiles.Dtos;
using Helia.Domain.Entities;

public class UserProfileMappingProfile : Profile
{
    public UserProfileMappingProfile()
    {
        CreateMap<UserProfile, UserProfileDto>().ReverseMap();
    }
}