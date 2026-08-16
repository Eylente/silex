using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommerceProductProvider : IFieldTypeProvider
{
    public string Key => "commerce.product";
    public string Category => "Commerce";
    public string DisplayName => "Товар (общее название, напр. 'Chair')";
    
    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;
    
    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Commerce.Product();
}