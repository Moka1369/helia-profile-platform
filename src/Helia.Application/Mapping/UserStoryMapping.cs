using AutoMapper;
using Helia.Application.Features.UserStory.Dtos;
using Helia.Domain.Entities;

public class UserStoryMapping : Profile
{
    public UserStoryMapping()
    {
        CreateMap<UserStoryItem, UserStoryItemDto>()
    .ReverseMap();
    }
}