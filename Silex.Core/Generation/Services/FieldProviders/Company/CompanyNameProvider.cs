using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Company;

public class CompanyNameProvider : IFieldTypeProvider
{
    public string Key => "company.name";
    public string Category => "Company";
    public string DisplayName => "Название компании";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Company.CompanyName();
}