namespace Helia.Domain.Entities;

public class UserInterest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string Title { get; set; } = "";          // z.B. "Malen & Basteln"
    public int Level { get; set; } = 50;             // 0..100
    public int SortOrder { get; set; } = 0;
    public bool IsAktiv { get; set; } = true;
}