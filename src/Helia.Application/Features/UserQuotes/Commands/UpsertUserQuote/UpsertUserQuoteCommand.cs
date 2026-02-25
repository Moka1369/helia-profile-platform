using MediatR;
using Helia.Application.Features.UserQuotes.Dtos;

namespace Helia.Application.Features.UserQuotes.Commands.UpsertUserQuote;

public record UpsertUserQuoteCommand(UserQuoteDto Model) : IRequest<Guid>;