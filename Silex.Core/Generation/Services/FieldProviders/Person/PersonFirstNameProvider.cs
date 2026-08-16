using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonFirstNameProvider : IFieldTypeProvider
{
    public string Key => "person.first_name";
    public string Category => "Person";
    public string DisplayName => "Имя (с учётом пола)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var gender = PersonLastNameProvider.ResolveGender(fieldOptions, rowValuesSoFar);
        return faker.Name.FirstName(gender);
    }
}