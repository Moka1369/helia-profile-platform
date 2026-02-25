namespace Helia.Application.Features.UserStats.Dtos;

public class UserStatDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    public string Icon { get; set; } = "bi-info-circle";
    public string Title { get; set; } = "";
    public string Value { get; set; } = "";
    public string? SubText { get; set; }

    public int SortOrder { get; set; }
    public bool IsAktiv { get; set; } = true;
}