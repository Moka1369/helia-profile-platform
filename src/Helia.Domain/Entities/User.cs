using System;

namespace Helia.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid(); // Eindeutige ID (Primärschlüssel)

    public string FirstName { get; set; } = ""; // Vorname
    public string LastName { get; set; } = ""; // Nachname
    public string Email { get; set; } = ""; // E-Mail-Adresse
    public string PhoneNumber { get; set; } = ""; // Telefonnummer
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Erstellungszeitpunkt
    public bool IsAktiv { get; set; } = true; // Status (aktiv/deaktiviert)
    public bool IsAdmin { get; set; } = false;
    public List<Picture> Pictures { get; set; } = new();
    public UserProfile? Profile { get; set; }
    public List<UserStat> Stats { get; set; } = new();
    public List<UserInterest> Interests { get; set; } = new();
    public List<UserStoryItem> StoryItems { get; set; } = new();
    public List<UserQuote> Quotes { get; set; } = new();
}
