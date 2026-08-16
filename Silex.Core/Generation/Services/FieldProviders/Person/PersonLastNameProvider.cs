using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonLastNameProvider : IFieldTypeProvider
{
    public string Key => "person.last_name";
    public string Category => "Person";
    public string DisplayName => "Фамилия";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var gender = ResolveGender(fieldOptions, rowValuesSoFar);
        return faker.Name.LastName(gender);
    }

    internal static Bogus.DataSets.Name.Gender? ResolveGender(
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        string? sourceColumn = fieldOptions?.GetValueOrDefault("source_column") as string;
        string? genderValue = sourceColumn != null
            ? rowValuesSoFar.GetValueOrDefault(sourceColumn) as string
            : fieldOptions?.GetValueOrDefault("gender") as string;

        return genderValue switch
        {
            "male" => Bogus.DataSets.Name.Gender.Male,
            "female" => Bogus.DataSets.Name.Gender.Female,
            _ => null
        };
    }
}