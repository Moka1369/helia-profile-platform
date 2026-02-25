using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserQuotes.Commands.SoftDeleteUserQuote;

public class SoftDeleteUserQuoteHandler : IRequestHandler<SoftDeleteUserQuoteCommand>
{
    private readonly IUserService _service;
    public SoftDeleteUserQuoteHandler(IUserService service) => _service = service;
    public async Task Handle(SoftDeleteUserQuoteCommand request, CancellationToken ct)
        => await _service.SoftDeleteUserQuoteAsync(request.Id, ct);
}