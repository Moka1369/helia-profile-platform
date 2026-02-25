using MediatR;

namespace Helia.Application.Features.Pictures.Commands.DeletePicture;

public record DeletePictureCommand(Guid PictureId) : IRequest;