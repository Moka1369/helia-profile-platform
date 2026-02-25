// Restore
using MediatR;
namespace Helia.Application.Features.UserStory.Commands.RestoreUserStoryItem;
public record RestoreUserStoryItemCommand(Guid Id) : IRequest;