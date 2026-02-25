using MediatR;
using Helia.Application.Features.UserStats.Dtos;

namespace Helia.Application.Features.UserStats.Queries.GetUserStats;

public record GetUserStatsQuery(Guid UserId, bool IncludeInactive = false)
    : IRequest<List<UserStatDto>>;