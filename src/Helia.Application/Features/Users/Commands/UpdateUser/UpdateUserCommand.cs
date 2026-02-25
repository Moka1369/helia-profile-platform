using Helia.Application.Features.Users.Dtos;
using MediatR;

namespace Helia.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(UserDto Model) : IRequest;