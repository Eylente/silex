using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommerceEan8Provider : IFieldTypeProvider
{
    public string Key => "commerce.ean8";
    public string Category => "Commerce";
    public string DisplayName => "Штрихкод EAN-8";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Commerce.Ean8();
    }
}