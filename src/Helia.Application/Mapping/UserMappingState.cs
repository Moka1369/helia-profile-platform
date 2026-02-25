using AutoMapper;
using Helia.Application.Features.UserStats.Dtos;

using Helia.Domain.Entities;

namespace Helia.Application.Features.Mapping;

public class UserMappingState : Profile
{
    public UserMappingState()
    {
        CreateMap<UserStat, UserStatDto>().ReverseMap();
    }
}
