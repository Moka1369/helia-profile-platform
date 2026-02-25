using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Application.Features.UserStats.Dtos;
using Helia.Application.Features.UserInterests.Dtos;

namespace Helia.Application.Features.PublicProfile.Queries.GetPublicProfileExtras;

public class GetPublicProfileExtrasHandler
    : IRequestHandler<GetPublicProfileExtrasQuery, (List<UserStatDto> Stats, List<UserInterestDto> Interests)>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetPublicProfileExtrasHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<(List<UserStatDto> Stats, List<UserInterestDto> Interests)> Handle(
        GetPublicProfileExtrasQuery request, CancellationToken ct)
    {
        var stats = await _service.GetUserStatsAsync(request.UserId,false, ct);
        var interests = await _service.GetUserInterestsAsync(request.UserId,false, ct);

        return (_mapper.Map<List<UserStatDto>>(stats),
                _mapper.Map<List<UserInterestDto>>(interests));
    }
}