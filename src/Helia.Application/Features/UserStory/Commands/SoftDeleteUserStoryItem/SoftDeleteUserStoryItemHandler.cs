using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserStory.Commands.SoftDeleteUserStoryItem;

public class SoftDeleteUserStoryItemHandler : IRequestHandler<SoftDeleteUserStoryItemCommand>
{
    private readonly IUserService _service;
    public SoftDeleteUserStoryItemHandler(IUserService service) => _service = service;
    public async Task Handle(SoftDeleteUserStoryItemCommand request, CancellationToken ct)
        => await _service.SoftDeleteUserStoryItemAsync(request.Id, ct);
}