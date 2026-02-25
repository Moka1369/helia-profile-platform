namespace Helia.Domain.Entities;

public class UserStat
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Icon { get; set; } = "bi-info-circle"; // z.B. "bi-geo-alt"
    public string Title { get; set; } = "";              // z.B. "Wohnort"
    public string Value { get; set; } = "";              // z.B. "Roding"
    public string? SubText { get; set; }                 // z.B. "Deutschland"

    public int SortOrder { get; set; } = 0;
    public bool IsAktiv { get; set; } = true;
}