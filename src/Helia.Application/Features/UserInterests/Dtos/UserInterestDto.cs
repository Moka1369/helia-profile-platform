namespace Helia.Application.Features.UserInterests.Dtos;

public class UserInterestDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public string Title { get; set; } = "";
    public int Level { get; set; } = 50;

    public int SortOrder { get; set; }
    public bool IsAktiv { get; set; } = true;
}