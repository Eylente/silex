using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public static class PasswordHasherFactory
{
    public static IPasswordHasher Create(PasswordAlgorithm algorithm, HasherSettings settings) =>
        algorithm switch
        {
            PasswordAlgorithm.Argon2id => new Argon2Hasher(settings.Argon2, settings.OutputFormat),
            PasswordAlgorithm.BCrypt => new BCryptHasher(settings.BCryptWorkFactor),
            PasswordAlgorithm.Pbkdf2 => new Pbkdf2Hasher(settings.Pbkdf2Iterations, settings.Pbkdf2Algorithm, settings.OutputFormat),
            PasswordAlgorithm.Scrypt => new ScryptHasher(settings.Scrypt, settings.OutputFormat),
            PasswordAlgorithm.Sha256Legacy => new LegacySha256Hasher(),
            PasswordAlgorithm.Md5Legacy => new Md5LegacyHasher(),
            PasswordAlgorithm.Sha1Legacy => new Sha1LegacyHasher(),
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Неизвестный алгоритм хэширования.")
        };
}