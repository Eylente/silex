namespace Silex.Core.Security.Models;

public abstract record JwtSigningKey;

public sealed record HmacSigningKey(string Secret) : JwtSigningKey;

public sealed record RsaSigningKey(string PrivateKeyPem) : JwtSigningKey;

public sealed record EcdsaSigningKey(string PrivateKeyPem) : JwtSigningKey;