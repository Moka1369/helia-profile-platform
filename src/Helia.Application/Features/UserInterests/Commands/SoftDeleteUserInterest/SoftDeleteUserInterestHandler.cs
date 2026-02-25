using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserInterests.Commands.SoftDeleteUserInterest;

public class SoftDeleteUserInterestHandler : IRequestHandler<SoftDeleteUserInterestCommand>
{
    private readonly IUserService _service;
    public SoftDeleteUserInterestHandler(IUserService service) => _service = service;

    public async Task Handle(SoftDeleteUserInterestCommand request, CancellationToken ct)
        => await _service.SoftDeleteUserInterestAsync(request.InterestId, ct);
}