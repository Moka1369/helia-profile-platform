using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserStats.Commands.RestoreUserStat;

public class RestoreUserStatHandler : IRequestHandler<RestoreUserStatCommand>
{
    private readonly IUserService _service;
    public RestoreUserStatHandler(IUserService service) => _service = service;

    public async Task Handle(RestoreUserStatCommand request, CancellationToken ct)
        => await _service.RestoreUserStatAsync(request.StatId, ct);
}