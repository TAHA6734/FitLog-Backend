using System.Security.Cryptography;
using System.Text;

namespace FitLog.Infrastructure.Security;

public static class EncryptionHelper
{
    private static readonly byte[] Key = Convert.FromBase64String("bsJ7cGIj3j4XWOeWZirTqbvpweM39+f8EXvoWwxMYE8=");
    private static readonly byte[] IV = Convert.FromBase64String("gbKtituJiyoLMcu6MnQz3w==");

    public static string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        return Convert.ToBase64String(encryptedBytes);
    }

    public static string Decrypt(string cipherText)
    {
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = IV;

        using var decryptor = aes.CreateDecryptor();
        var cipherBytes = Convert.FromBase64String(cipherText);
        var decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

        return Encoding.UTF8.GetString(decryptedBytes);
    }
}
