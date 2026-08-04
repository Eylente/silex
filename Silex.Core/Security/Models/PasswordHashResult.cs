namespace Silex.Core.Security.Models;

public record PasswordHashResult(
    string Hash,
    string? Salt,
    string Algorithm,
    bool SaltEmbeddedInHash,
    string? ParametersJson = null
    );