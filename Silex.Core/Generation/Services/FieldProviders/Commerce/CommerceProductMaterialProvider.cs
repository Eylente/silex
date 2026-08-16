using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommerceProductMaterialProvider : IFieldTypeProvider
{
    public string Key => "commerce.product_material";
    public string Category => "Commerce";
    public string DisplayName => "Материал продукта";
    
    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;
    
    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Commerce.ProductMaterial();
}