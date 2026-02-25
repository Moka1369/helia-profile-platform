using MediatR;
using Helia.Application.Features.UserInterests.Dtos;

namespace Helia.Application.Features.UserInterests.Commands.UpsertUserInterest;

public record UpsertUserInterestCommand(UserInterestDto Model) : IRequest<Guid>;