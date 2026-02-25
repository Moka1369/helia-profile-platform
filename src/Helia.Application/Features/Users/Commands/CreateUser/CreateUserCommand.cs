using Helia.Application.Features.Users.Dtos;
using MediatR;

namespace Helia.Application.Features.Users.Commands.CreateUser;

public record CreateUserCommand(UserDto UserDto, string StartPassword, bool IsAdmin) : IRequest<Guid>;

//Command: Etwas ausfüren(z.B. neuen Kunden speichern).
//Meditor Vorteile :Testbarkeit : jeder Anfrage und Handler ist separate testbar.
/*  record :
    •	Sehr kurz.
    •	Nur sinnvoll, wenn du keine Kommentare und keine Setter brauchst.
    •	Alle Werte werden nur im Konstruktor gesetzt, z. B.:
    var user = new UserDto("Max", "Muster", "max@muster.de", "012345678", "Musterstraße 1"); */
