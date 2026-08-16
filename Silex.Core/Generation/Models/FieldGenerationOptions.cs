namespace Silex.Core.Generation.Models;

public record FieldGenerationOptions(
    bool IsUnique = false,
    int MaxUniquenessRetries = 5
);