using System.Text.Json.Serialization;

namespace Helia.Application.Features.Pictures.Dtos;

public record class PictureDto
{
    public Guid Id { get; set; } // ✅ wichtig fürs Edit
    /// <summary>Name des Bildes</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Url des Bildes</summary>
    public string? Url { get; set; } // wird automatisch gesetzt nach Upload

    /// <summary>Description</summary>
    public string? Discription { get; set; } = string.Empty;

    /// <summary>IsAktiv</summary>
    public bool IsAktiv { get; set; } = true;
    public string Category { get; set; } = "Alle";
}
/* RECORD : Ein DTO (Data Transfer Object) ist eine reine Datenstruktur ohne Logik.
z.B. ===>>>> public string AddressText { get; init; } = string.Empty;
init bedeutet: nur beim Erstellen setzbar (nicht mehr änderbar danach)
sehr gut geeignet für DTOs, Query-Resultate, Events usw.
Vorteile:
•	immutable (nicht nachträglich veränderbar)
•	passt perfekt für DTOs
•	clean & lesbar */
