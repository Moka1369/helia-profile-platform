using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.Pictures.Commands.DeletePicture;

public class DeletePictureHandler : IRequestHandler<DeletePictureCommand>
{
    private readonly IUserService _service;

    public DeletePictureHandler(IUserService service) => _service = service;

    public async Task Handle(DeletePictureCommand request, CancellationToken ct)
    {
        await _service.DeletePictureByIdAsync(request.PictureId, ct);
    }
}