using Helia.Application.Interfaces;
using MediatR;

namespace Helia.Application.Features.Users.Commands.DeleteUser;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, Unit>
{
    private readonly IUserService _service;

    public DeleteUserHandler(IUserService service)
    {
        _service = service;
    }

    public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken token)
    {
        Console.WriteLine($"🧪 [Handler] Lösche Benutzer mit ID: {request.UserId}");
        await _service.DeleteUserByIdAsync(request.UserId, token);
        return Unit.Value;
    }
}
