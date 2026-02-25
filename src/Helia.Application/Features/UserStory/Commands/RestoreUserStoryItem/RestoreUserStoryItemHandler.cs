using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.UserStory.Commands.RestoreUserStoryItem;

public class RestoreUserStoryItemHandler : IRequestHandler<RestoreUserStoryItemCommand>
{
    private readonly IUserService _service;
    public RestoreUserStoryItemHandler(IUserService service) => _service = service;
    public async Task Handle(RestoreUserStoryItemCommand request, CancellationToken ct)
        => await _service.RestoreUserStoryItemAsync(request.Id, ct);
}