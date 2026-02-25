using AutoMapper;
using Helia.Application.Features.Users.Dtos;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;
using MediatR;

namespace Helia.Application.Features.Users.Commands.CreateUser;

//Meditor Vorteile : jeder Handler macht nur genau eine Sache.
public class CreateUserHandler : IRequestHandler<CreateUserCommand, Guid>
{
    private readonly IMapper _mapper;
    private readonly IUserService _service;

    public CreateUserHandler(IMapper mapper, IUserService service)
    {
        _mapper = mapper;
        _service = service;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken token)
    {
        var user = _mapper.Map<User>(request.UserDto);
        try
        {
            // Wichtig: Erst die Domänen-Entität speichern, damit sie eine Id bekommt, die wir für die Identity brauchen.
            await _service.AddUserAsync(user, token);

            // Jetzt haben wir die Id des Domain Users und können den Identity User anlegen, der für Authentifizierung und Autorisierung zuständig ist.
            await _service.CreateIdentityForUserAsync(user.Id, user.Email, request.StartPassword, request.IsAdmin, token: token);

        }
        catch
        {
            await _service.DeleteUserByIdAsync(user.Id, token); // Rollback: Falls die Identity-Erstellung fehlschlägt, löschen wir den Domain User, um Inkonsistenzen zu vermeiden.
            throw; // Fehler weiterwerfen, damit er im UI angezeigt werden kann.
        }
        return user.Id;
    }
}
