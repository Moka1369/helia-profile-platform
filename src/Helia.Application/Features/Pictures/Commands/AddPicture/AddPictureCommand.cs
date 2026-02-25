using MediatR;
using Microsoft.AspNetCore.Components.Forms;

namespace Helia.Application.Features.Pictures.Commands.AddPicture;

public record AddPictureCommand(
    Guid UserId,
    byte[] Content,
    string FileName,
    string ContentType,
    string Name,
    string? Description,
    string Category
) : IRequest<Guid>;