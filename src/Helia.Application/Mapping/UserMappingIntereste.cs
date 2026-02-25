using AutoMapper;
using Helia.Application.Features.UserInterests.Dtos;
using Helia.Domain.Entities;

namespace Helia.Application.Features.Mapping;

public class UserMappingIntereste : Profile
{
    public UserMappingIntereste()
    {
       CreateMap<UserInterest, UserInterestDto>().ReverseMap();
    }
}
