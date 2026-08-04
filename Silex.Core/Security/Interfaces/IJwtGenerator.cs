using Silex.Core.Security.Models;

namespace Silex.Core.Security.Interfaces;

public interface IJwtGenerator
{
    string GenerateSeedToken(string subject, JwtOptions options);
    JwtKeyPairResult GenerateKeyPair(JwtAlgorithm algorithm, int rsaKeySizeBits = 2048);
}