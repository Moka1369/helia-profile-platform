using MediatR;
using Helia.Application.Features.UserQuotes.Dtos;

namespace Helia.Application.Features.UserQuotes.Queries.GetUserQuotes;

public record GetUserQuotesQuery(Guid UserId, bool IncludeInactive = false) : IRequest<List<UserQuoteDto>>;