using System.Security.Cryptography;
using OtpNet;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;

namespace Silex.Core.Security.Services;

public class TotpGenerator : ITotpGenerator
{
    public string GenerateSecret(int byteLength = 20)
    {
        byte[] secretBytes = RandomNumberGenerator.GetBytes(byteLength);
        return Base32Encoding.ToString(secretBytes);
    }

    public string GenerateOtpUri(string issuer, string userEmail, string base32Secret)
    {
        string encodedIssuer = Uri.EscapeDataString(issuer);
        string encodedUser = Uri.EscapeDataString(userEmail);
        return $"otpauth://totp/{encodedIssuer}:{encodedUser}?secret={base32Secret}&issuer={encodedIssuer}";
    }

    public TotpSeedResult GenerateSeedBundle(string issuer, string userEmail)
    {
        string secret = GenerateSecret();
        string uri = GenerateOtpUri(issuer, userEmail, secret);
        string currentCode = GenerateCode(secret);

        return new TotpSeedResult(secret, uri, currentCode);
    }

    public string GenerateCode(string base32Secret)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(base32Secret);

        byte[] secretBytes = Base32Encoding.ToBytes(base32Secret.Trim().ToUpperInvariant());
        var totp = new Totp(secretBytes);
        return totp.ComputeTotp();
    }
}