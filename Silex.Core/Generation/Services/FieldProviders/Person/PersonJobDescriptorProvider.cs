using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Person;

public class PersonJobDescriptorProvider : IFieldTypeProvider
{
    public string Key => "person.job_descriptor";
    public string Category => "Person";
    public string DisplayName => "Уровень должности (Senior/Junior и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Name.JobDescriptor();
    }
}