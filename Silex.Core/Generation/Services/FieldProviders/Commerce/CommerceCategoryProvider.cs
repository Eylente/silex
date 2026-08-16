using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommerceCategoryProvider : IFieldTypeProvider
{
    public string Key => "commerce.category";
    public string Category => "Commerce";
    public string DisplayName => "Категория товара";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Commerce.Categories(1)[0];
    }
}