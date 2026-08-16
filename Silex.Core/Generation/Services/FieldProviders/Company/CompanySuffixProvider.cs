using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Company;

public class CompanySuffixProvider : IFieldTypeProvider
{
    public string Key => "company.suffix";
    public string Category => "Company";
    public string DisplayName => "Форма организации (Inc./LLC и т.п.)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Company.CompanySuffix();
    }
}