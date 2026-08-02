using System;
using System.Security.Cryptography;
using System.Text;
using Silex.Core.Interfaces;
using Silex.Core.Models;

namespace Silex.Core.Services;

public class Pbkdf2Hasher : IPasswordHasher
{
    private readonly int _iterations;
    private readonly HashAlgorithmName _algorithm;

    public Pbkdf2Hasher(int iterations = 1000, HashAlgorithmName? algorithm = null)
    {
        _iterations = iterations;
        _algorithm = algorithm ?? HashAlgorithmName.SHA256;
    }

    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Pbkdf2;
    public string AlgorithmName => $"PBKDF2 ({_algorithm.Name})";

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            _iterations,
            _algorithm,
            32);

        return new PasswordHashResult(
            Hash: Convert.ToBase64String(hash),
            Salt: Convert.ToBase64String(salt),
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: false
        );
    }
}