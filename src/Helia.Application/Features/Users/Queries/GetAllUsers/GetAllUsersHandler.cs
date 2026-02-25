using AutoMapper;
using Helia.Application.Features.Users.Dtos;
using Helia.Application.Interfaces;
using MediatR;

namespace Helia.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly IMapper _mapper;
    private readonly IUserService _service;

    public GetAllUsersHandler(IMapper mapper, IUserService service)
    {
        _mapper = mapper;
        _service = service;
    }

    public async Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken token)
    {
        var users = await _service.GetAllUsersAsync(token);
        return _mapper.Map<List<UserDto>>(users);
    }
}
