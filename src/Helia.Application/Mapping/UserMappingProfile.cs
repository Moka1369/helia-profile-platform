using AutoMapper;
using Helia.Application.Features.Users.Dtos;
using Helia.Application.Features.Pictures.Dtos;
using Helia.Domain.Entities;

namespace Helia.Application.Features.Mapping;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<UserDto, User>();
        CreateMap<User, UserDto>(); // für Rückwärts-Mapping in der Liste
        CreateMap<PictureDto, Picture>();
        CreateMap<Picture, PictureDto>();
    }
}
