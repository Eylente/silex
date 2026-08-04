using Silex.Core.Security.Models;

namespace Silex.Core.Security.Interfaces;

public interface ITotpGenerator
{
    string GenerateSecret(int byteLength = 20);
    string GenerateOtpUri(string issuer, string userEmail, string base32Secret);
    string GenerateCode(string base32Secret);
    TotpSeedResult GenerateSeedBundle(string issuer, string userEmail);
}