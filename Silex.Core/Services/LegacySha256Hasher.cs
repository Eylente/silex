using System;
using System.Security.Cryptography;
using System.Text;
using Silex.Core.Interfaces;
using Silex.Core.Models;

namespace Silex.Core.Services;

public class LegacySha256Hasher : IPasswordHasher
{
    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Sha256Legacy;
    public string AlgorithmName => "SHA256";

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] combinedBytes = [.. salt, .. passwordBytes];

        byte[] hashBytes = SHA256.HashData(combinedBytes);

        return new PasswordHashResult(
            Hash: Convert.ToBase64String(hashBytes),
            Salt: Convert.ToBase64String(salt),
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: false
        );
    }
}