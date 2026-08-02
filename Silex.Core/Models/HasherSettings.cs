using System.Security.Cryptography;

namespace Silex.Core.Models;

public class HasherSettings
{
    public Argon2Options Argon2 { get; set; } = new();
    public int BCryptWorkFactor { get; set; } = 4;
    public int Pbkdf2Iterations { get; set; } = 1000;
    public HashAlgorithmName Pbkdf2Algorithm { get; set; } = HashAlgorithmName.SHA256;
}