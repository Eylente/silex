using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Org.BouncyCastle.Crypto.Generators;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public class ScryptHasher : IConfigurableOutputHasher
{
    private readonly ScryptOptions _options;

    public ScryptHasher(ScryptOptions? options = null, PasswordOutputFormat outputFormat = PasswordOutputFormat.Phc)
    {
        _options = options ?? new ScryptOptions();
        ValidateCostFactor(_options.CostFactor);
        OutputFormat = outputFormat;
    }

    public PasswordAlgorithm Algorithm => PasswordAlgorithm.Scrypt;
    public string AlgorithmName => "scrypt";
    public PasswordOutputFormat OutputFormat { get; set; }

    public PasswordHashResult Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);

        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = SCrypt.Generate(
            Encoding.UTF8.GetBytes(password),
            salt,
            _options.CostFactor,
            _options.BlockSize,
            _options.Parallelization,
            32);

        if (OutputFormat == PasswordOutputFormat.Phc)
        {
            int logN = (int)Math.Log2(_options.CostFactor);
            string phc = $"$scrypt$ln={logN},r={_options.BlockSize},p={_options.Parallelization}" +
                         $"${ToUnpaddedBase64(salt)}${ToUnpaddedBase64(hash)}";

            return new PasswordHashResult(phc, null, AlgorithmName, SaltEmbeddedInHash: true);
        }

        string parametersJson = JsonSerializer.Serialize(new
        {
            n = _options.CostFactor,
            r = _options.BlockSize,
            p = _options.Parallelization
        });

        return new PasswordHashResult(
            Hash: Convert.ToBase64String(hash),
            Salt: Convert.ToBase64String(salt),
            Algorithm: AlgorithmName,
            SaltEmbeddedInHash: false,
            ParametersJson: parametersJson);
    }

    private static void ValidateCostFactor(int costFactor)
    {
        bool isPowerOfTwo = costFactor > 1 && (costFactor & (costFactor - 1)) == 0;
        if (!isPowerOfTwo)
        {
            throw new ArgumentOutOfRangeException(
                nameof(costFactor),
                costFactor,
                "CostFactor (N) для scrypt должен быть степенью двойки (например, 4096, 16384, 65536).");
        }
    }

    private static string ToUnpaddedBase64(byte[] data) =>
        Convert.ToBase64String(data).TrimEnd('=');
}