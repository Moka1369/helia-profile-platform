using MediatR;
using Helia.Application.Features.UserStats.Dtos;
using Helia.Application.Features.UserInterests.Dtos;

namespace Helia.Application.Features.PublicProfile.Queries.GetPublicProfileExtras;

public record GetPublicProfileExtrasQuery(Guid UserId)
    : IRequest<(List<UserStatDto> Stats, List<UserInterestDto> Interests)>;