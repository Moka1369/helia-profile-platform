namespace Helia.Domain.Entities;

public enum StorySection
{
    Stations = 0,     // Stationen
    Memories = 1      // Erinnerungen
}

public class UserStoryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public StorySection Section { get; set; } = StorySection.Stations;

    public string Title { get; set; } = "";          // z.B. "Umzug nach Deutschland"
    public string? TimeText { get; set; }            // z.B. "2022" oder "2016 - 2018"
    public string? Location { get; set; }            // z.B. "Roding"
    public string? Description { get; set; }         // kurzer Text

    public int SortOrder { get; set; } = 0;
    public bool IsAktiv { get; set; } = true;
}