using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserQuotes.Commands.RestoreUserQuote;

public class RestoreUserQuoteHandler : IRequestHandler<RestoreUserQuoteCommand>
{
    private readonly IUserService _service;
    public RestoreUserQuoteHandler(IUserService service) => _service = service;
    public async Task Handle(RestoreUserQuoteCommand request, CancellationToken ct)
        => await _service.RestoreUserQuoteAsync(request.Id, ct);
}