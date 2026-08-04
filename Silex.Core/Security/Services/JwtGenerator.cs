using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public class JwtGenerator : IJwtGenerator
{
    public string GenerateSeedToken(string subject, JwtOptions options)
    {
        ValidateKeyMatchesAlgorithm(options.SigningKey, options.Algorithm);

        var header = new { alg = options.Algorithm.ToString(), typ = "JWT" };

        long iat = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var payloadDict = new Dictionary<string, object>
        {
            ["sub"] = subject,
            ["iss"] = options.Issuer,
            ["aud"] = options.Audience,
            ["iat"] = iat
        };

        if (options.Lifetime.HasValue)
        {
            payloadDict["exp"] = DateTimeOffset.UtcNow.Add(options.Lifetime.Value).ToUnixTimeSeconds();
        }

        if (options.CustomClaims != null)
        {
            foreach (var (key, value) in options.CustomClaims)
            {
                payloadDict[key] = value;
            }
        }

        string headerBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(header)));
        string payloadBase64 = Base64UrlEncode(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payloadDict)));
        string unsignedToken = $"{headerBase64}.{payloadBase64}";

        byte[] signatureBytes = SignToken(
            Encoding.UTF8.GetBytes(unsignedToken),
            options.SigningKey,
            options.Algorithm);

        return $"{unsignedToken}.{Base64UrlEncode(signatureBytes)}";
    }

    public JwtKeyPairResult GenerateKeyPair(JwtAlgorithm algorithm, int rsaKeySizeBits = 2048) => algorithm switch
    {
        JwtAlgorithm.RS256 or JwtAlgorithm.RS384 or JwtAlgorithm.RS512
            => GenerateRsaKeyPair(algorithm, rsaKeySizeBits),
        JwtAlgorithm.ES256 or JwtAlgorithm.ES384 or JwtAlgorithm.ES512
            => GenerateEcdsaKeyPair(algorithm),
        _ => throw new ArgumentException(
            $"У алгоритма {algorithm} нет пары ключей — используется общий секрет (HMAC).",
            nameof(algorithm))
    };

    private static JwtKeyPairResult GenerateRsaKeyPair(JwtAlgorithm algorithm, int keySizeBits)
    {
        if (keySizeBits is not (2048 or 3072 or 4096))
        {
            throw new ArgumentOutOfRangeException(
                nameof(keySizeBits),
                keySizeBits,
                "Допустимые размеры ключа RSA: 2048, 3072 или 4096 бит.");
        }

        using var rsa = RSA.Create(keySizeBits);
        return new JwtKeyPairResult(
            rsa.ExportPkcs8PrivateKeyPem(),
            rsa.ExportSubjectPublicKeyInfoPem(),
            algorithm);
    }

    private static JwtKeyPairResult GenerateEcdsaKeyPair(JwtAlgorithm algorithm)
    {
        ECCurve curve = algorithm switch
        {
            JwtAlgorithm.ES256 => ECCurve.NamedCurves.nistP256,
            JwtAlgorithm.ES384 => ECCurve.NamedCurves.nistP384,
            JwtAlgorithm.ES512 => ECCurve.NamedCurves.nistP521,
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm))
        };

        using var ecdsa = ECDsa.Create(curve);
        return new JwtKeyPairResult(
            ecdsa.ExportPkcs8PrivateKeyPem(),
            ecdsa.ExportSubjectPublicKeyInfoPem(),
            algorithm);
    }

    private static byte[] SignToken(byte[] unsignedBytes, JwtSigningKey signingKey, JwtAlgorithm algorithm)
    {
        switch (algorithm)
        {
            case JwtAlgorithm.HS256 or JwtAlgorithm.HS384 or JwtAlgorithm.HS512:
                var hmacKey = (HmacSigningKey)signingKey;
                ArgumentException.ThrowIfNullOrEmpty(hmacKey.Secret);
                using (HMAC hmac = algorithm switch
                {
                    JwtAlgorithm.HS384 => new HMACSHA384(Encoding.UTF8.GetBytes(hmacKey.Secret)),
                    JwtAlgorithm.HS512 => new HMACSHA512(Encoding.UTF8.GetBytes(hmacKey.Secret)),
                    _ => new HMACSHA256(Encoding.UTF8.GetBytes(hmacKey.Secret))
                })
                {
                    return hmac.ComputeHash(unsignedBytes);
                }

            case JwtAlgorithm.RS256 or JwtAlgorithm.RS384 or JwtAlgorithm.RS512:
                var rsaKey = (RsaSigningKey)signingKey;
                using (RSA rsa = RSA.Create())
                {
                    rsa.ImportFromPem(rsaKey.PrivateKeyPem);
                    HashAlgorithmName rsaHash = algorithm switch
                    {
                        JwtAlgorithm.RS384 => HashAlgorithmName.SHA384,
                        JwtAlgorithm.RS512 => HashAlgorithmName.SHA512,
                        _ => HashAlgorithmName.SHA256
                    };
                    return rsa.SignData(unsignedBytes, rsaHash, RSASignaturePadding.Pkcs1);
                }

            case JwtAlgorithm.ES256 or JwtAlgorithm.ES384 or JwtAlgorithm.ES512:
                var ecKey = (EcdsaSigningKey)signingKey;
                using (ECDsa ecdsa = ECDsa.Create())
                {
                    ecdsa.ImportFromPem(ecKey.PrivateKeyPem);
                    HashAlgorithmName ecHash = algorithm switch
                    {
                        JwtAlgorithm.ES384 => HashAlgorithmName.SHA384,
                        JwtAlgorithm.ES512 => HashAlgorithmName.SHA512,
                        _ => HashAlgorithmName.SHA256
                    };
                    return ecdsa.SignData(unsignedBytes, ecHash);
                }

            default:
                throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Неизвестный алгоритм подписи JWT.");
        }
    }

    private static void ValidateKeyMatchesAlgorithm(JwtSigningKey signingKey, JwtAlgorithm algorithm)
    {
        bool isValid = algorithm switch
        {
            JwtAlgorithm.HS256 or JwtAlgorithm.HS384 or JwtAlgorithm.HS512 => signingKey is HmacSigningKey,
            JwtAlgorithm.RS256 or JwtAlgorithm.RS384 or JwtAlgorithm.RS512 => signingKey is RsaSigningKey,
            JwtAlgorithm.ES256 or JwtAlgorithm.ES384 or JwtAlgorithm.ES512 => signingKey is EcdsaSigningKey,
            _ => false
        };

        if (!isValid)
        {
            throw new ArgumentException(
                $"Ключ типа {signingKey.GetType().Name} не подходит для алгоритма {algorithm}.",
                nameof(signingKey));
        }
    }

    private static string Base64UrlEncode(byte[] input) =>
        Convert.ToBase64String(input).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}