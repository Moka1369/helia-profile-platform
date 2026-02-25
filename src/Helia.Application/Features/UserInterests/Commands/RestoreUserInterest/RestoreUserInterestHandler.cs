using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserInterests.Commands.RestoreUserInterest;

public class RestoreUserInterestHandler : IRequestHandler<RestoreUserInterestCommand>
{
    private readonly IUserService _service;
    public RestoreUserInterestHandler(IUserService service) => _service = service;

    public async Task Handle(RestoreUserInterestCommand request, CancellationToken ct)
        => await _service.RestoreUserInterestAsync(request.InterestId, ct);
}