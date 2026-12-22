namespace WebApplaud.FileSystems {
	public static class FilePathCrypter {

		
		
	}

	/*
	 
	 public static class AesGcmStringCrypto
{
    private const int SaltSize  = 16;
    private const int NonceSize = 12;   // GCM standard nonce
    private const int TagSize   = 16;   // GCM auth tag
    private const int KeySize   = 32;   // 256-bit
    private const int Iterations = 600_000;

    public static string Encrypt(string plainText, string password)
    {
        byte[] salt  = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);

        byte[] key;
        using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            key = kdf.GetBytes(KeySize);

        byte[] plainBytes  = Encoding.UTF8.GetBytes(plainText);
        byte[] cipherBytes = new byte[plainBytes.Length];
        byte[] tag         = new byte[TagSize];

        // .NET 8+:  new AesGcm(key, TagSize)
        // .NET Core 3.0 – .NET 7:  new AesGcm(key)
        using (var aes = new AesGcm(key, TagSize))
            aes.Encrypt(nonce, plainBytes, cipherBytes, tag);

        byte[] result = new byte[SaltSize + NonceSize + TagSize + cipherBytes.Length];
        int off = 0;
        Buffer.BlockCopy(salt,        0, result, off, SaltSize);                 off += SaltSize;
        Buffer.BlockCopy(nonce,       0, result, off, NonceSize);               off += NonceSize;
        Buffer.BlockCopy(tag,         0, result, off, TagSize);                off += TagSize;
        Buffer.BlockCopy(cipherBytes, 0, result, off, cipherBytes.Length);

        return Convert.ToBase64String(result);
    }

    public static string Decrypt(string cipherText, string password)
    {
        byte[] data = Convert.FromBase64String(cipherText);

        if (data.Length < SaltSize + NonceSize + TagSize)
            throw new CryptographicException("Ciphertext is too short or corrupted.");

        byte[] salt        = new byte[SaltSize];
        byte[] nonce       = new byte[NonceSize];
        byte[] tag         = new byte[TagSize];
        int    cipherLen   = data.Length - SaltSize - NonceSize - TagSize;
        byte[] cipherBytes = new byte[cipherLen];

        Buffer.BlockCopy(data, 0, salt,                        0, SaltSize);
        Buffer.BlockCopy(data, SaltSize,                       nonce, 0, NonceSize);
        Buffer.BlockCopy(data, SaltSize + NonceSize,           tag,   0, TagSize);
        Buffer.BlockCopy(data, SaltSize + NonceSize + TagSize, cipherBytes, 0, cipherLen);

        byte[] key;
        using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            key = kdf.GetBytes(KeySize);

        byte[] plainBytes = new byte[cipherBytes.Length];
        using (var aes = new AesGcm(key, TagSize))
            aes.Decrypt(nonce, cipherBytes, tag, plainBytes);   // throws if tag mismatch

        return Encoding.UTF8.GetString(plainBytes);
    }
}

// ============================================================================
//  Demo / usage
// ============================================================================

public static class Demo
{
    public static void Main()
    {
        const string secret   = "Hello, AES-256! Привет, мир! 🔐";
        const string password = "correct horse battery staple";

        Console.WriteLine($"Original:  {secret}");

        string encGcm = AesGcmStringCrypto.Encrypt(secret, password);
        string decGcm = AesGcmStringCrypto.Decrypt(encGcm, password);
        Console.WriteLine();
        Console.WriteLine($"GCM  encrypted ({encGcm.Length} chars): {encGcm}");
        Console.WriteLine($"GCM  decrypted: {decGcm}");
        Console.WriteLine(decGcm == secret ? "GCM round-trip: OK" : "GCM round-trip: FAILED");
    }
}

	 */
}
