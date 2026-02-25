using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;

namespace Helia.Application.Features.UserInterests.Commands.UpsertUserInterest;

public class UpsertUserInterestHandler : IRequestHandler<UpsertUserInterestCommand, Guid>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public UpsertUserInterestHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(UpsertUserInterestCommand request, CancellationToken ct)
    {
        if (request.Model.Id == Guid.Empty)
        {
            var entity = _mapper.Map<UserInterest>(request.Model);
            entity.Id = Guid.NewGuid();
            entity.IsAktiv = true;

            await _service.AddUserInterestAsync(entity, ct);
            return entity.Id;
        }

        var existing = await _service.GetUserInterestByIdAsync(request.Model.Id, ct);
        if (existing is null) return Guid.Empty;

        _mapper.Map(request.Model, existing);
        await _service.UpdateUserInterestAsync(existing, ct);
        return existing.Id;
    }
}