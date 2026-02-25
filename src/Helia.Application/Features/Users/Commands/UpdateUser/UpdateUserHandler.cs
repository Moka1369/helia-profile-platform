using AutoMapper;
using Helia.Application.Interfaces;
using MediatR;

namespace Helia.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public UpdateUserHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task Handle(UpdateUserCommand request, CancellationToken token)
    {
        var user = await _service.GetUserByIdAsync(request.Model.Id, token);
        if (user is null)
            return;

        // 1) Delete zuerst (Hard Delete) oder Soft Delete
        if (request.Model.DeletedPictureIds?.Count > 0)
        {
            // Hard delete aus der Collection (EF löscht je nach Cascade/Orphan rules)
            user.Pictures.RemoveAll(p => request.Model.DeletedPictureIds.Contains(p.Id));

            // oder Soft delete:
            // foreach (var p in user.Pictures.Where(p => request.Model.DeletedPictureIds.Contains(p.Id)))
            //     p.IsAktiv = false;
        }

        // 2) Map alles (User Felder + Pictures Add/Update)
        _mapper.Map(request.Model, user);

        // 3) FK für neue Pictures setzen (wichtig!)
        foreach (var p in user.Pictures)
            p.UserId = user.Id;

        await _service.UpdateUserAsync(user, token);
    }


}