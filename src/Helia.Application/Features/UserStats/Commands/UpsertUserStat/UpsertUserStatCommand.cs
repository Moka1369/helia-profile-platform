using MediatR;
using Helia.Application.Features.UserStats.Dtos;

namespace Helia.Application.Features.UserStats.Commands.UpsertUserStat;

public record UpsertUserStatCommand(UserStatDto Model) : IRequest<Guid>;