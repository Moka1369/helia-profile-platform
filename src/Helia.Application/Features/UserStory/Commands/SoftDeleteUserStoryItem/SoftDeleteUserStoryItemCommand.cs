// SoftDelete
using MediatR;
namespace Helia.Application.Features.UserStory.Commands.SoftDeleteUserStoryItem;
public record SoftDeleteUserStoryItemCommand(Guid Id) : IRequest;