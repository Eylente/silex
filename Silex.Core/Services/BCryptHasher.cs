using System;
using BCrypt.Net;
using Silex.Core.Interfaces;
using Silex.Core.Models;

namespace Silex.Core.Services;

public class BCryptHasher : IPasswordHasher
{
    public PasswordAlgorithm Algorithm => PasswordAlgorithm.BCrypt;
    public string AlgorithmName => "BCrypt";
    public int WorkFactor { get; }

    public BCryptHasher(int workFactor = 4)
    {
        if (workFactor is < 4 or > 31)
        {
            throw new ArgumentOutOfRangeException(nameof(workFactor), "Work Factor должен быть от 4 до 31.");
        }
        WorkFactor = workFactor;
    }

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        string hash = BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);

        return new PasswordHashResult(
            Hash: hash,
            Salt: null,
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: true
        );
    }
}