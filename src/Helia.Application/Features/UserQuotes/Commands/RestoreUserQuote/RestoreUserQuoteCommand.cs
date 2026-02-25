using MediatR;
namespace Helia.Application.Features.UserQuotes.Commands.RestoreUserQuote;
public record RestoreUserQuoteCommand(Guid Id) : IRequest;