using AutoMapper;
using Helia.Application.Features.Users.Dtos;
using Helia.Application.Interfaces;
using MediatR;

namespace Helia.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IMapper _mapper;
    private readonly IUserService _service;

    public GetUserByIdHandler(IMapper mapper, IUserService service)
    {
        _mapper = mapper;
        _service = service;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken token)
    {
        var user= await _service.GetUserByIdAsync(request.Id,token);
        return user is null ? null : _mapper.Map<UserDto>(user);
    }
}
