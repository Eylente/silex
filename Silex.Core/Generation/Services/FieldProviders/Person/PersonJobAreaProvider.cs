using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonJobAreaProvider : IFieldTypeProvider
{
    public string Key => "person.job_area";
    public string Category => "Person";
    public string DisplayName => "Отдел/направление";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Name.JobArea();
    }
}