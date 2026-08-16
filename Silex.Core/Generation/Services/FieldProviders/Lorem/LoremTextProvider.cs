using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Lorem;

public class LoremTextProvider : IFieldTypeProvider
{
    public string Key => "lorem.text";
    public string Category => "Lorem";
    public string DisplayName => "Произвольный текст (от предложения до абзацев)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Lorem.Text();
    }
}