using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

/// <summary>
/// В отличие от commerce.color (название цвета словом, напр. "red"),
/// возвращает HEX-код (напр. "#a1b2c3") — для UI-настроек, аватаров, тем оформления.
/// </summary>

public class InternetColorProvider : IFieldTypeProvider
{
    public string Key => "internet.color_hex";
    public string Category => "Internet";
    public string DisplayName => "Цвет (HEX-код)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Internet.Color();
    }
}