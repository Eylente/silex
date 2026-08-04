namespace Silex.Core.Security.Models;

public record JwtKeyPairResult(
    string PrivateKeyPem,
    string PublicKeyPem,
    JwtAlgorithm Algorithm
);