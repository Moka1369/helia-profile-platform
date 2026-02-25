using Helia.Application.Features.Users.Dtos;
using MediatR;

namespace Helia.Application.Features.Users.Queries.GetAllUsers;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;

//Query: Etwas abfragen(z.B. alle Kunden holen).
//IRequest<List<UserDto>> : Eine Anfrage mit Rückgabewert.
