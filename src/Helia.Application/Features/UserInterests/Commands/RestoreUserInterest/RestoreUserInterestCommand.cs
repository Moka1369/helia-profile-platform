using MediatR;

namespace Helia.Application.Features.UserInterests.Commands.RestoreUserInterest;

public record RestoreUserInterestCommand(Guid InterestId) : IRequest;