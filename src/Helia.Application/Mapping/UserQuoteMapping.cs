using AutoMapper;
using Helia.Application.Features.UserQuotes.Dtos;
using Helia.Domain.Entities;

public class UserQuoteMapping : Profile
{
    public UserQuoteMapping()
    {
        CreateMap<UserQuote, UserQuoteDto>()
    .ReverseMap();
    }
}