using MediatR;

namespace Helia.Application.Features.UserStats.Commands.SoftDeleteUserStat;

public record SoftDeleteUserStatCommand(Guid StatId) : IRequest;