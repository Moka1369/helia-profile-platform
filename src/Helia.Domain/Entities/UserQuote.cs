namespace Helia.Domain.Entities;

public class UserQuote
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Text { get; set; } = "";            // das Zitat
    public string? Author { get; set; }               // z.B. "Helia", "Mama", "Papa"
    public string? Role { get; set; }                 // z.B. "Mama", "Freundin" (optional)
    public string? PhotoUrl { get; set; }             // z.B. "/uploads/xxx.jpg"

    public int SortOrder { get; set; } = 0;
    public bool IsAktiv { get; set; } = true;
}