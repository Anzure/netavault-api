namespace NetaVault.Api.Storage;

public sealed class LocalFileStorage
{
    private readonly string _basePath = "data";

    public async Task SaveAsync(Guid id, byte[] encrypted, byte[] iv)
    {
        Directory.CreateDirectory(_basePath);

        var filePath = Path.Combine(_basePath, $"{id}.bin");
        var ivPath = Path.Combine(_basePath, $"{id}.iv");

        await File.WriteAllBytesAsync(filePath, encrypted);
        await File.WriteAllBytesAsync(ivPath, iv);
    }
}