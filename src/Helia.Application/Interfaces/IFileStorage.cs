namespace Helia.Application.Interfaces;

public interface IFileStorage
{
    Task<string> SaveAsync(byte[] content, string fileName, CancellationToken ct);
}