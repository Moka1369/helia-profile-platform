namespace Helia.Application.Features.UserStory.Dtos;

public class UserStoryItemDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public int Section { get; set; } // 0=Stations, 1=Memories

    public string Title { get; set; } = "";
    public string? TimeText { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }

    public int SortOrder { get; set; } = 0;
    public bool IsAktiv { get; set; } = true;
}