using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public class Pbkdf2Hasher : IConfigurableOutputHasher
{
    private readonly int _iterations;
    private readonly HashAlgorithmName _algorithm;

    public Pbkdf2Hasher(
        int iterations = 1000,
        HashAlgorithmName? algorithm = null,
        PasswordOutputFormat outputFormat = PasswordOutputFormat.Phc)
    {
        _iterations = iterations;
        _algorithm = algorithm ?? HashAlgorithmName.SHA256;
        OutputFormat = outputFormat;
    }

    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Pbkdf2;
    public string AlgorithmName => $"PBKDF2 ({_algorithm.Name})";
    public PasswordOutputFormat OutputFormat { get; set; }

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

        if (OutputFormat == PasswordOutputFormat.Phc)
        {
            string algId = $"pbkdf2-{_algorithm.Name!.ToLowerInvariant()}";
            string phc = $"${algId}$i={_iterations}${ToUnpaddedBase64(salt)}${ToUnpaddedBase64(hash)}";

            return new PasswordHashResult(phc, null, AlgorithmName, SaltEmbeddedInHash: true);
        }

        string parametersJson = JsonSerializer.Serialize(new
        {
            i = _iterations,
            alg = _algorithm.Name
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