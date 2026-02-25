namespace Helia.Domain.Entities;

public class UserProfile
{
    public Guid UserId { get; set; }          // PK + FK
    public User User { get; set; } = null!;

    public string Headline { get; set; } = "";  // z.B. "Ich bin perfekt"
    public string AboutMe { get; set; } = "";   // langer Text
    public string Country { get; set; } = "";
    public string City { get; set; } = "";

    public DateTime? BirthDate { get; set; }
    public string Website { get; set; } = "";
}