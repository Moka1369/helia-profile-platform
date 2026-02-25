using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Application.Features.UserStory.Dtos;

namespace Helia.Application.Features.UserStory.Queries.GetUserStory;

public class GetUserStoryHandler : IRequestHandler<GetUserStoryQuery, List<UserStoryItemDto>>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetUserStoryHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<List<UserStoryItemDto>> Handle(GetUserStoryQuery request, CancellationToken ct)
    {
        var items = await _service.GetUserStoryAsync(request.UserId, request.IncludeInactive, ct);
        return _mapper.Map<List<UserStoryItemDto>>(items);
    }
}