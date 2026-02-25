using MediatR;
using Helia.Application.Features.UserProfiles.Dtos;

namespace Helia.Application.Features.UserProfiles.Queries.GetUserProfileByUserId;
public record GetUserProfileByUserIdQuery(Guid UserId)
    : IRequest<UserProfileDto?>;