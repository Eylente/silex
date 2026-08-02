using System;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;
using Silex.Core.Interfaces;
using Silex.Core.Models;

namespace Silex.Core.Services;

public class Argon2Hasher : IPasswordHasher
{
    private readonly Argon2Options _options;

    public Argon2Hasher(Argon2Options? options = null)
    {
        _options = options ?? new Argon2Options();
    }

    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Argon2id;
    public string AlgorithmName => "Argon2id";

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] salt = RandomNumberGenerator.GetBytes(16);

        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = _options.Parallelism,
            Iterations = _options.Iterations,
            MemorySize = _options.MemoryKb
        };

        byte[] hash = argon2.GetBytes(32);

        return new PasswordHashResult(
            Hash: Convert.ToBase64String(hash),
            Salt: Convert.ToBase64String(salt),
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: false
        );
    }
}