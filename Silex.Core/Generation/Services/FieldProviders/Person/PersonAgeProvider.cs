using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonAgeProvider : IFieldTypeProvider
{
    public string Key => "person.age";
    public string Category => "Person";
    public string DisplayName => "Возраст (диапазон)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new IntRangeSettings(Min: 18, Max: 65));
        return settings.Max - settings.Min + 1;
    }

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new IntRangeSettings(Min: 18, Max: 65));
        return faker.Random.Int(settings.Min, settings.Max);
    }
}