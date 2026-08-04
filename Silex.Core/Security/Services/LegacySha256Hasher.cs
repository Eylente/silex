using System.Security.Cryptography;
using System.Text;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public class LegacySha256Hasher : IPasswordHasher
{
    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Sha256Legacy;
    public string AlgorithmName => "SHA256";

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hashBytes = SHA256.HashData([.. salt, .. Encoding.UTF8.GetBytes(password)]);

        return new PasswordHashResult(
            Hash: Convert.ToBase64String(hashBytes),
            Salt: Convert.ToBase64String(salt),
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: false);
    }
}