using AutoMapper;
using MediatR;
using Helia.Application.Features.Pictures.Dtos;
using Helia.Application.Interfaces;

namespace Helia.Application.Features.Pictures.Queries.GetPicturesByUserId;

public class GetPicturesByUserIdHandler : IRequestHandler<GetPicturesByUserIdQuery, List<PictureDto>>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public GetPicturesByUserIdHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<List<PictureDto>> Handle(GetPicturesByUserIdQuery request, CancellationToken ct)
    {
        var pics = await _service.GetPicturesByUserIdAsync(request.UserId, ct);
        return _mapper.Map<List<PictureDto>>(pics);
    }
}