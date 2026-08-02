namespace Silex.Core.Models;

public record PasswordHashResult(
    string Hash,
    string? Salt,
    string Algorithm,
    bool SaltEmbeddedInHash
    );