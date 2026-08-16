using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonJobTypeProvider : IFieldTypeProvider
{
    public string Key => "person.job_type";
    public string Category => "Person";
    public string DisplayName => "Роль (Manager/Coordinator и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Name.JobType();
    }
}