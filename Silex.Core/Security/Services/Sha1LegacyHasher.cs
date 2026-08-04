using System.Security.Cryptography;
using System.Text;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

/// <summary>
/// Несолёный SHA1 — только для эмуляции старых систем. Небезопасен, не использовать как реальный алгоритм защиты.
/// </summary>
public class Sha1LegacyHasher : IPasswordHasher
{
    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Sha1Legacy;
    public string AlgorithmName => "SHA1 (unsalted, legacy)";

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] hashBytes = SHA1.HashData(Encoding.UTF8.GetBytes(password));
        string hex = Convert.ToHexString(hashBytes).ToLowerInvariant();

        return new PasswordHashResult(hex, null, AlgorithmName, SaltEmbeddedInHash: false);
    }
}