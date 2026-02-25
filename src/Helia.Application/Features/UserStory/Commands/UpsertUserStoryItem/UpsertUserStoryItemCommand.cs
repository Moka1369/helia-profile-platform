using MediatR;
using Helia.Application.Features.UserStory.Dtos;

namespace Helia.Application.Features.UserStory.Commands.UpsertUserStoryItem;

public record UpsertUserStoryItemCommand(UserStoryItemDto Model) : IRequest<Guid>;