using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Company;

public class CompanyBsPhraseProvider : IFieldTypeProvider
{
    public string Key => "company.bs_phrase";
    public string Category => "Company";
    public string DisplayName => "Корпоративная «вода» (buzzword-фраза)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Company.Bs();
    }
}