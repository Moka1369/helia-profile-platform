using MediatR;

namespace Helia.Application.Features.UserStats.Commands.RestoreUserStat;

public record RestoreUserStatCommand(Guid StatId) : IRequest;