namespace Helia.Application.Features.UserQuotes.Dtos;

public class UserQuoteDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public string Text { get; set; } = "";
    public string? Author { get; set; }
    public string? Role { get; set; }
    public string? PhotoUrl { get; set; }

    public int SortOrder { get; set; } = 0;
    public bool IsAktiv { get; set; } = true;
}