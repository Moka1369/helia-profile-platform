using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserStats.Commands.SoftDeleteUserStat;

public class SoftDeleteUserStatHandler : IRequestHandler<SoftDeleteUserStatCommand>
{
    private readonly IUserService _service;
    public SoftDeleteUserStatHandler(IUserService service) => _service = service;

    public async Task Handle(SoftDeleteUserStatCommand request, CancellationToken ct)
        => await _service.SoftDeleteUserStatAsync(request.StatId, ct);
}