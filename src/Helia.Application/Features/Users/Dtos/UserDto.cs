using Helia.Application.Features.UserProfiles.Dtos;
using Helia.Application.Features.Pictures.Dtos;
namespace Helia.Application.Features.Users.Dtos;

public class UserDto
{
    public Guid Id { get; set; }

    /// <summary>Vorname des Benutzers</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Nachname des Benutzers</summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>E-Mail-Adresse</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>Telefonnummer</summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>Description</summary>
    // public string Description { get; set; } = string.Empty;

    /// <summary>Website Adresse</summary>
    // public string Website { get; set; } = string.Empty;

    /// <summary>Klasse Nummer</summary>
    // public int? Klasse { get; set; }

    /// <summary>Relation</summary>
    // public int Relation { get; set; } = 0;

    /// <summary>DateOfBirth</summary>
    // public DateTime? DateOfBirth { get; set; }

    /// <summary>IsAktiv</summary>
    public bool IsAktiv { get; set; } = true;
    public bool IsAdmin { get; set; } = false;
    public List<PictureDto> Pictures { get; set; } = new();
    public UserProfileDto? Profile { get; set; }
    public List<Guid> DeletedPictureIds { get; set; } = new(); // ✅

}
/* RECORD : Ein DTO (Data Transfer Object) ist eine reine Datenstruktur ohne Logik.
z.B. ===>>>> public string AddressText { get; init; } = string.Empty;
init bedeutet: nur beim Erstellen setzbar (nicht mehr änderbar danach)
sehr gut geeignet für DTOs, Query-Resultate, Events usw.
Vorteile:
•	immutable (nicht nachträglich veränderbar)
•	passt perfekt für DTOs
•	clean & lesbar */
