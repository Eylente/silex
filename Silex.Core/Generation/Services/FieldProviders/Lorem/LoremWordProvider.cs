using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Lorem;

public class LoremWordProvider : IFieldTypeProvider
{
    public string Key => "lorem.word";
    public string Category => "Lorem";
    public string DisplayName => "Слово";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Lorem.Word();
    }
}