using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Application.Features.UserStats.Dtos;

namespace Helia.Application.Features.UserStats.Queries.GetUserStats;

public class GetUserStatsHandler : IRequestHandler<GetUserStatsQuery, List<UserStatDto>>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetUserStatsHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<List<UserStatDto>> Handle(GetUserStatsQuery request, CancellationToken ct)
    {
        var items = await _service.GetUserStatsAsync(request.UserId, request.IncludeInactive, ct);
        return _mapper.Map<List<UserStatDto>>(items);
    }
}