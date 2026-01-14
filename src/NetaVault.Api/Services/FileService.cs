using NetaVault.Api.Domain;
using NetaVault.Api.Security;
using NetaVault.Api.Storage;

namespace NetaVault.Api.Services;

public sealed class FileService
{
    private readonly LocalFileStorage _storage;
    private readonly AesEncryption _encryption;

    public FileService(
        LocalFileStorage storage,
        AesEncryption encryption)
    {
        _storage = storage;
        _encryption = encryption;
    }

    public async Task<Guid> UploadAsync(IFormFile file)
    {
        var id = Guid.NewGuid();

        await using var stream = file.OpenReadStream();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);

        var encrypted = _encryption.Encrypt(ms.ToArray(), out var iv);

        await _storage.SaveAsync(id, encrypted, iv);

        return id;
    }
}