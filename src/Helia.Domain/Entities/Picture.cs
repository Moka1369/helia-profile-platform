using System;

namespace Helia.Domain.Entities;

public class Picture
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string? Discription { get; set; }
    public bool IsAktiv { get; set; } = true;
    public string Category { get; set; } = "Alle"; // "Ich", "Familie", "Freunde", "Verwandten"
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
