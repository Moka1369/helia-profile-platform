using MediatR;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.Pictures.Commands.UpdatePicture;

public class UpdatePictureHandler : IRequestHandler<UpdatePictureCommand>
{
    private readonly IUserService _service;

    public UpdatePictureHandler(IUserService service) => _service = service;

    public async Task Handle(UpdatePictureCommand request, CancellationToken ct)
    {
        var pic = await _service.GetPictureByIdAsync(request.PictureId, ct);
        if (pic is null) return;

        pic.Name = request.Name ?? "";
        pic.Discription = request.Description;
        pic.Category = string.IsNullOrWhiteSpace(request.Category) ? "Alle" : request.Category;

        await _service.UpdatePictureAsync(pic, ct);
    }
}