using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Custom;

public class CustomRangeProvider : IFieldTypeProvider
{
    public string Key => "custom.range";
    public string Category => "Custom";
    public string DisplayName => "Числовой диапазон (свой)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new IntRangeSettings());
        return settings.Max - settings.Min + 1;
    }

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new IntRangeSettings());
        return faker.Random.Int(settings.Min, settings.Max);
    }
}