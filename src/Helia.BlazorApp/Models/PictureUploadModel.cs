using Helia.Application.Features.Users.Dtos;
using Helia.Application.Features.Pictures.Dtos;
using Microsoft.AspNetCore.Components.Forms;

namespace Helia.BlazorApp.Models;

public class PictureUploadModel
{
    public IBrowserFile? File { get; set; }
    public PictureDto Data { get; set; } = new();
    public string? PreviewUrl { get; set; }   // ✅ für Live-Vorschau
    public bool MarkedForDelete { get; set; } // ✅ fürs Edit/Löschen
      
}
