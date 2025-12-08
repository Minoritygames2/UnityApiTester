using System;
using System.Security.Cryptography;
using System.Text;

public class PacketEncryption
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int IvSize = 16;
    private const int Iterations = 100000;

    public string Encrypt(string plainText, string secret)
    {
        var plainBytes = Encoding.UTF8.GetBytes(plainText);

        var salt = GenerateRandomBytes(SaltSize);
        var iv = GenerateRandomBytes(IvSize);

        var key = DeriveKey(secret, salt);

        byte[] cipherBytes;

        using (var aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using (var encryptor = aes.CreateEncryptor())
            {
                cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
            }
        }

        byte[] result = new byte[SaltSize + IvSize + cipherBytes.Length];

        Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
        Buffer.BlockCopy(iv, 0, result, SaltSize, IvSize);
        Buffer.BlockCopy(cipherBytes, 0, result, SaltSize + IvSize, cipherBytes.Length);

        return Convert.ToBase64String(result);
    }

    public bool TryDecrypt(string encryptedStr, string secret, out string result, out string error)
    {
        result = "";
        error = "";

        try
        {
            var bytes = Convert.FromBase64String(encryptedStr);

            var salt = new byte[SaltSize];
            var iv = new byte[IvSize];
            var cipherBytes = new byte[bytes.Length - SaltSize - IvSize];

            Buffer.BlockCopy(bytes, 0, salt, 0, SaltSize);
            Buffer.BlockCopy(bytes, SaltSize, iv, 0, IvSize);
            Buffer.BlockCopy(bytes, SaltSize + IvSize, cipherBytes, 0, cipherBytes.Length);

            var key = DeriveKey(secret, salt);
            byte[] resultBytes;

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var decryptor = aes.CreateDecryptor())
                {
                    resultBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                }
            }

            result = Encoding.UTF8.GetString(resultBytes);
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
        
    }

    private byte[] DeriveKey(string password, byte[] salt)
    {
        using (var rfc = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
        {
            return rfc.GetBytes(KeySize);
        }
    }

    private byte[] GenerateRandomBytes(int size)
    {
        var bytes = new byte[size];
        using (var rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(bytes);
        }
        return bytes;
    }
}
