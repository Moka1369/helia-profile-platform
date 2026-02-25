using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;

namespace Helia.Application.Features.UserStory.Commands.UpsertUserStoryItem;

public class UpsertUserStoryItemHandler : IRequestHandler<UpsertUserStoryItemCommand, Guid>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public UpsertUserStoryItemHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(UpsertUserStoryItemCommand request, CancellationToken ct)
    {
        if (request.Model.Id == Guid.Empty)
        {
            var entity = _mapper.Map<UserStoryItem>(request.Model);
            entity.Id = Guid.NewGuid();
            entity.IsAktiv = true;

            await _service.AddUserStoryItemAsync(entity, ct);
            return entity.Id;
        }

        var existing = await _service.GetUserStoryItemByIdAsync(request.Model.Id, ct);
        if (existing is null) return Guid.Empty;

        _mapper.Map(request.Model, existing);
        await _service.UpdateUserStoryItemAsync(existing, ct);
        return existing.Id;
    }
}