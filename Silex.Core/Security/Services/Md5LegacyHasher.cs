using System.Security.Cryptography;
using System.Text;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

/// <summary>
/// Несолёный MD5 — только для эмуляции очень старых систем. Небезопасен, не использовать как реальный алгоритм защиты.
/// </summary>
public class Md5LegacyHasher : IPasswordHasher
{
    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Md5Legacy;
    public string AlgorithmName => "MD5 (unsalted, legacy)";

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] hashBytes = MD5.HashData(Encoding.UTF8.GetBytes(password));
        string hex = Convert.ToHexString(hashBytes).ToLowerInvariant();

        return new PasswordHashResult(hex, null, AlgorithmName, SaltEmbeddedInHash: false);
    }
}