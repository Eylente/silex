using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommerceColorProvider : IFieldTypeProvider
{
    public string Key => "commerce.color";
    public string Category => "Commerce";
    public string DisplayName => "Цвет товара";
    
    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;
    
    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.Commerce.Color();
}