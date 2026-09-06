namespace Silex.Core.Generation.Models;

public record ColumnSpec(
    string Name,
    string ProviderKey,
    IReadOnlyDictionary<string, object>? FieldOptions,
    FieldGenerationOptions GenerationOptions,
    bool IsPrimaryKey = false,
    ForeignKeyRef? ForeignKey = null,
    PasswordHashingOptions? Hashing = null
);