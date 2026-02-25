namespace Helia.Application.Features.UserProfiles.Dtos;

public class UserProfileDto
{
    public Guid UserId { get; set; }

    public string Headline { get; set; } = "";
    public string AboutMe { get; set; } = "";

    public DateTime? BirthDate { get; set; }

    public string Website { get; set; } = "";
    public string Country { get; set; } = "";
    public string City { get; set; } = "";
}