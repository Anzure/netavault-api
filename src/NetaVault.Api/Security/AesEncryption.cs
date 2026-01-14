using System.Security.Cryptography;

namespace NetaVault.Api.Security;

public sealed class AesEncryption
{
    private readonly byte[] _key;

    public AesEncryption(byte[] key)
    {
        if (key.Length != 32)
            throw new ArgumentException("Key must be 256-bit");

        _key = key;
    }

    public byte[] Encrypt(byte[] data, out byte[] iv)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();
        iv = aes.IV;

        using var encryptor = aes.CreateEncryptor();
        return encryptor.TransformFinalBlock(data, 0, data.Length);
    }
}