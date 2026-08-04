using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Konscious.Security.Cryptography;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public class Argon2Hasher : IConfigurableOutputHasher
{
    private readonly Argon2Options _options;

    public Argon2Hasher(Argon2Options? options = null, PasswordOutputFormat outputFormat = PasswordOutputFormat.Phc)
    {
        _options = options ?? new Argon2Options();
        OutputFormat = outputFormat;
    }

    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Argon2id;
    public string AlgorithmName => "Argon2id";
    public PasswordOutputFormat OutputFormat { get; set; }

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

        if (OutputFormat == PasswordOutputFormat.Phc)
        {
            string phc = $"$argon2id$v=19$m={_options.MemoryKb},t={_options.Iterations},p={_options.Parallelism}" +
                         $"${ToUnpaddedBase64(salt)}${ToUnpaddedBase64(hash)}";

            return new PasswordHashResult(phc, null, AlgorithmName, SaltEmbeddedInHash: true);
        }

        string parametersJson = JsonSerializer.Serialize(new
        {
            m = _options.MemoryKb,
            t = _options.Iterations,
            p = _options.Parallelism
        });

        return new PasswordHashResult(
            Hash: Convert.ToBase64String(hash),
            Salt: Convert.ToBase64String(salt),
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: false,
            ParametersJson: parametersJson);
    }

    private static string ToUnpaddedBase64(byte[] data) =>
        Convert.ToBase64String(data).TrimEnd('=');
}