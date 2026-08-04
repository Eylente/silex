namespace Silex.Core.Security.Models;

public record JwtOptions(
    JwtSigningKey SigningKey,
    string Issuer = "Silex",
    string Audience = "SilexUsers",
    JwtAlgorithm Algorithm = JwtAlgorithm.HS256,
    TimeSpan? Lifetime = null,
    Dictionary<string, object>? CustomClaims = null
);