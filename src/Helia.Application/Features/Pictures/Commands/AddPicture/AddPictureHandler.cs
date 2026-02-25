using MediatR;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;

namespace Helia.Application.Features.Pictures.Commands.AddPicture;

public class AddPictureHandler : IRequestHandler<AddPictureCommand, Guid>
{
    private readonly IUserService _service;
    private readonly IFileStorage _storage;

    public AddPictureHandler(IUserService service, IFileStorage storage)
    {
        _service = service;
        _storage = storage;
    }

    public async Task<Guid> Handle(AddPictureCommand request, CancellationToken ct)
    {
        var url = await _storage.SaveAsync(request.Content, request.FileName, ct);

        var pic = new Picture
        {
            UserId = request.UserId,
            Url = url,
            Name = string.IsNullOrWhiteSpace(request.Name) ? request.FileName : request.Name,
            Discription = request.Description,
            Category = string.IsNullOrWhiteSpace(request.Category) ? "Alle" : request.Category,
            IsAktiv = true
        };

        await _service.AddPictureAsync(pic, ct);
        return pic.Id;
    }
}