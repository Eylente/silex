using Silex.Core.Models;

namespace Silex.Core.Interfaces;

public interface IJwtGenerator
{
    string GenerateSeedToken(string subject, JwtOptions options);
    JwtKeyPairResult GenerateKeyPair(JwtAlgorithm algorithm, int rsaKeySizeBits = 2048);
}