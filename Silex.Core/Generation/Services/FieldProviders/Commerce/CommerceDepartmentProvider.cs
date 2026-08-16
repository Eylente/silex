using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommerceDepartmentProvider : IFieldTypeProvider
{
    public string Key => "commerce.department";
    public string Category => "Commerce";
    public string DisplayName => "Отдел товаров (категория магазина)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new SingleIntSettings(Value: 3));
        return faker.Commerce.Department(settings.Value);
    }
}