namespace NetaVault.Api.Tests.Security;

using System.Security.Cryptography;
using NetaVault.Api.Security;
using Xunit;

public sealed class AesEncryptionTests
{
    [Fact]
    public void Encrypt_ReturnsDifferentData()
    {
        var key = RandomNumberGenerator.GetBytes(32);
        var aes = new AesEncryption(key);

        var input = "hello"u8.ToArray();

        var encrypted = aes.Encrypt(input, out _);

        Assert.NotEqual(input, encrypted);
    }
}
