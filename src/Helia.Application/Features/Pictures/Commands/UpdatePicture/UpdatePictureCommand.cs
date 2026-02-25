using MediatR;

namespace Helia.Application.Features.Pictures.Commands.UpdatePicture;

public record UpdatePictureCommand(Guid PictureId, string Name, string? Description, string Category) : IRequest;