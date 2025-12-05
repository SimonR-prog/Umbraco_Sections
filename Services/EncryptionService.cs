using System.Security.Cryptography;
using Umbraco_Sections.Services.Interfaces;

namespace Umbraco_Sections.Services;

public class EncryptionService : IEncryptionService
{
    private readonly byte[] _encryptionKey;
    private readonly ILogger<EncryptionService> _logger;

    public EncryptionService(IConfiguration configuration, ILogger<EncryptionService> logger)
    {
        _encryptionKey = Convert.FromBase64String(configuration["EncryptionKey"]);
        _logger = logger;
    }

    public (string cipherText, string ivBase64) Encrypt(string plaintext)
    {
        try
        {
            using var aes = Aes.Create();
            aes.Key = _encryptionKey;
            aes.GenerateIV();

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plaintext);
            }

            return (Convert.ToBase64String(ms.ToArray()), Convert.ToBase64String(aes.IV));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return (null!, null!);
        }
    }

    public string EncryptWithIv(string plaintext, string ivBase64)
    {
        try
        {
            var iv = Convert.FromBase64String(ivBase64);

            using var aes = Aes.Create();
            aes.Key = _encryptionKey;
            aes.IV = iv;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plaintext);
            }

            return Convert.ToBase64String(ms.ToArray());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return null!;
        }
    }

    public string Decrypt(string cipherText, string ivBase64)
    {
        try
        {
            var iv = Convert.FromBase64String(ivBase64);
            var buffer = Convert.FromBase64String(cipherText);

            using var aes = Aes.Create();
            aes.Key = _encryptionKey;
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(buffer);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
            return null!;
        }
    }
}

