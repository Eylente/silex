namespace Silex.Core.Models;

public record JwtKeyPairResult(
    string PrivateKeyPem,
    string PublicKeyPem,
    JwtAlgorithm Algorithm
);