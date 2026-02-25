using AutoMapper;
using Helia.Application.Features.Users.Dtos;
using Helia.Application.Interfaces;
using MediatR;

namespace Helia.Application.Features.Users.Queries.GetUserByEmail;

public class GetUserByEmailHandler 
    : IRequestHandler<GetUserByEmailQuery, UserDto?>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetUserByEmailHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<UserDto?> Handle(GetUserByEmailQuery request, CancellationToken token)
    {
        var user = await _service.GetUserByEmailAsync(request.Email, token);
        return user is null ? null : _mapper.Map<UserDto>(user);
    }
}