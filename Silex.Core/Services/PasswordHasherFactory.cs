using System;
using Silex.Core.Interfaces;
using Silex.Core.Models;

namespace Silex.Core.Services;

public static class PasswordHasherFactory
{
    public static IPasswordHasher Create(PasswordAlgorithm algorithm, HasherSettings settings) =>
        algorithm switch
        {
            PasswordAlgorithm.Argon2id => new Argon2Hasher(settings.Argon2),
            PasswordAlgorithm.BCrypt => new BCryptHasher(settings.BCryptWorkFactor),
            PasswordAlgorithm.Pbkdf2 => new Pbkdf2Hasher(settings.Pbkdf2Iterations, settings.Pbkdf2Algorithm),
            PasswordAlgorithm.Sha256Legacy => new LegacySha256Hasher(),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Неизвестный алгоритм хэширования.")
        };
}