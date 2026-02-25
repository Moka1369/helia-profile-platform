using MediatR;
using AutoMapper;
using Helia.Application.Interfaces;
using Helia.Application.Features.UserProfiles.Dtos;


namespace Helia.Application.Features.UserProfiles.Queries.GetUserProfileByUserId;

public class GetUserProfileByUserIdHandler
    : IRequestHandler<GetUserProfileByUserIdQuery, UserProfileDto?>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetUserProfileByUserIdHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<UserProfileDto?> Handle(GetUserProfileByUserIdQuery request, CancellationToken ct)
    {
        var profile = await _service.GetUserProfileByUserIdAsync(request.UserId, ct);
        return profile is null ? null : _mapper.Map<UserProfileDto>(profile);
    }
}