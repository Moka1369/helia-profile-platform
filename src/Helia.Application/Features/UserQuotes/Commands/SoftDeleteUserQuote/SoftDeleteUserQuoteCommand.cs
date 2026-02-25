using MediatR;
namespace Helia.Application.Features.UserQuotes.Commands.SoftDeleteUserQuote;
public record SoftDeleteUserQuoteCommand(Guid Id) : IRequest;