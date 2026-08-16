using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Company;

public class CompanyCatchPhraseProvider : IFieldTypeProvider
{
    public string Key => "company.catch_phrase";
    public string Category => "Company";
    public string DisplayName => "Слоган компании";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Company.CatchPhrase();
    }
}