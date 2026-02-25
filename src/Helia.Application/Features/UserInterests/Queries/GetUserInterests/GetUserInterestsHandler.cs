using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Application.Features.UserInterests.Dtos;

namespace Helia.Application.Features.UserInterests.Queries.GetUserInterests;

public class GetUserInterestsHandler : IRequestHandler<GetUserInterestsQuery, List<UserInterestDto>>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetUserInterestsHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<List<UserInterestDto>> Handle(GetUserInterestsQuery request, CancellationToken ct)
    {
        var items = await _service.GetUserInterestsAsync(request.UserId, request.IncludeInactive, ct);
        return _mapper.Map<List<UserInterestDto>>(items);
    }
}