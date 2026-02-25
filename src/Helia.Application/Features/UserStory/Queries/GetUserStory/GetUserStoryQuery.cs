using MediatR;
using Helia.Application.Features.UserStory.Dtos;

namespace Helia.Application.Features.UserStory.Queries.GetUserStory;

public record GetUserStoryQuery(Guid UserId, bool IncludeInactive = false) : IRequest<List<UserStoryItemDto>>;