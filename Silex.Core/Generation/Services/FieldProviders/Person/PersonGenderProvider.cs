using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonGenderProvider : IFieldTypeProvider
{
    public string Key => "person.gender";
    public string Category => "Person";
    public string DisplayName => "Пол";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => 2;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.PickRandom("male", "female");
    }
}