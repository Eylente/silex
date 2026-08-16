using Bogus;
using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models.ProviderSettings;

namespace Silex.Core.Generation.Services.FieldProviders.Commerce;

public class CommercePriceProvider : IFieldTypeProvider
{
    public string Key => "commerce.price";
    public string Category => "Commerce";
    public string DisplayName => "Цена";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(Faker faker, IReadOnlyDictionary<string, object>? fieldOptions, IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        var settings = FieldOptionsConverter.To(fieldOptions, new DecimalRangeSettings(Min: 1m, Max: 1000m));
        return decimal.Parse(faker.Commerce.Price(settings.Min, settings.Max));
    }
}