using AutoMapper;
using MediatR;
using Helia.Application.Interfaces;
using Helia.Domain.Entities;

namespace Helia.Application.Features.UserQuotes.Commands.UpsertUserQuote;

public class UpsertUserQuoteHandler : IRequestHandler<UpsertUserQuoteCommand, Guid>
{
    private readonly IUserService _service;
    private readonly IMapper _mapper;

    public UpsertUserQuoteHandler(IUserService service, IMapper mapper)
    {
        _service = service;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(UpsertUserQuoteCommand request, CancellationToken ct)
    {
        if (request.Model.Id == Guid.Empty)
        {
            var entity = _mapper.Map<UserQuote>(request.Model);
            entity.Id = Guid.NewGuid();
            entity.IsAktiv = true;

            await _service.AddUserQuoteAsync(entity, ct);
            return entity.Id;
        }

        var existing = await _service.GetUserQuoteByIdAsync(request.Model.Id, ct);
        if (existing is null) return Guid.Empty;

        _mapper.Map(request.Model, existing);
        await _service.UpdateUserQuoteAsync(existing, ct);
        return existing.Id;
    }
}