using MediatR;
using Helia.Application.Features.Pictures.Dtos;

namespace Helia.Application.Features.Pictures.Queries.GetPicturesByUserId;

public record GetPicturesByUserIdQuery(Guid UserId) : IRequest<List<PictureDto>>;