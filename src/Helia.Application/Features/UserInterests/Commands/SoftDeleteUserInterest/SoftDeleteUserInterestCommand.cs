using MediatR;

namespace Helia.Application.Features.UserInterests.Commands.SoftDeleteUserInterest;

public record SoftDeleteUserInterestCommand(Guid InterestId) : IRequest;