using MediatR;
using Helia.Application.Features.UserInterests.Dtos;

namespace Helia.Application.Features.UserInterests.Queries.GetUserInterests;

public record GetUserInterestsQuery(Guid UserId, bool IncludeInactive = false)
    : IRequest<List<UserInterestDto>>;