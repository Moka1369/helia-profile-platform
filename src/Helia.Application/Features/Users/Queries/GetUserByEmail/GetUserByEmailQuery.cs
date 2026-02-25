using Helia.Application.Features.Users.Dtos;
using MediatR;

namespace Helia.Application.Features.Users.Queries.GetUserByEmail;

public record GetUserByEmailQuery(string Email) : IRequest<UserDto?>;