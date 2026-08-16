using Bogus;
using Fare;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Custom;

public class CustomPatternProvider : IFieldTypeProvider
{
    public string Key => "custom.pattern";
    public string Category => "Custom";
    public string DisplayName => "По паттерну (regex)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        if (fieldOptions?.GetValueOrDefault("pattern") is not string pattern || string.IsNullOrWhiteSpace(pattern))
        {
            throw new InvalidOperationException(
                "Для типа 'custom.pattern' нужно передать regex-паттерн в опции 'pattern'.");
        }

        var xeger = new Xeger(pattern, new Random(faker.Random.Int()));
        return xeger.Generate();
    }
}