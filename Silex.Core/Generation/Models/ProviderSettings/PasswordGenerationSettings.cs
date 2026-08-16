namespace Silex.Core.Generation.Models.ProviderSettings;

public record PasswordGenerationSettings(int Length = 12, bool Memorable = false);