using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Application.Features.UserQuotes.Dtos;

namespace Helia.Application.Features.UserQuotes.Queries.GetUserQuotes;

public class GetUserQuotesHandler : IRequestHandler<GetUserQuotesQuery, List<UserQuoteDto>>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetUserQuotesHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<List<UserQuoteDto>> Handle(GetUserQuotesQuery request, CancellationToken ct)
    {
        var items = await _service.GetUserQuotesAsync(request.UserId, request.IncludeInactive, ct);
        return _mapper.Map<List<UserQuoteDto>>(items);
    }
}