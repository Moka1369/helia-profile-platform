using Helia.Application.Interfaces;

namespace Helia.BlazorApp.Services;

public class LocalFileStorage : IFileStorage
{
    private readonly IWebHostEnvironment _env;

    public LocalFileStorage(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string> SaveAsync(byte[] content, string fileName, CancellationToken ct)
    {
        var folder = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);

        var safeName = Path.GetFileName(fileName);
        var fullName = $"{Guid.NewGuid()}_{safeName}";
        var path = Path.Combine(folder, fullName);

        await File.WriteAllBytesAsync(path, content, ct);

        return $"/uploads/{fullName}";
    }
}