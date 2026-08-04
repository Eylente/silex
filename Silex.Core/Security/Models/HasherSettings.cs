using System.Security.Cryptography;

namespace Silex.Core.Security.Models;

public class HasherSettings
{
    public Argon2Options Argon2 { get; set; } = new();
    public int BCryptWorkFactor { get; set; } = 4;
    public int Pbkdf2Iterations { get; set; } = 1000;
    public HashAlgorithmName Pbkdf2Algorithm { get; set; } = HashAlgorithmName.SHA256;
    public ScryptOptions Scrypt { get; set; } = new();
    public PasswordOutputFormat OutputFormat { get; set; } = PasswordOutputFormat.Phc;
}