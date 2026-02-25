using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;

namespace Helia.Application.Features.UserStats.Commands.UpsertUserStat;

public class UpsertUserStatHandler : IRequestHandler<UpsertUserStatCommand, Guid>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public UpsertUserStatHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(UpsertUserStatCommand request, CancellationToken ct)
    {
        if (request.Model.Id == Guid.Empty)
        {
            var entity = _mapper.Map<UserStat>(request.Model);
            entity.Id = Guid.NewGuid();
            entity.IsAktiv = true;

            await _service.AddUserStatAsync(entity, ct);
            return entity.Id;
        }

        var existing = await _service.GetUserStatByIdAsync(request.Model.Id, ct);
        if (existing is null) return Guid.Empty;

        _mapper.Map(request.Model, existing);
        await _service.UpdateUserStatAsync(existing, ct);
        return existing.Id;
    }
}