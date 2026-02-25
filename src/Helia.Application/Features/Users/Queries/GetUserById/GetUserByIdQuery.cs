using Helia.Application.Features.Users.Dtos;
using MediatR;

namespace Helia.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;

//Query: Etwas abfragen(z.B. alle Kunden holen).
//IRequest<List<UserDto>> : Eine Anfrage mit Rückgabewert.
