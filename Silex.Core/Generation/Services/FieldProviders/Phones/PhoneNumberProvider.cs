using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Phones;

public class PhoneNumberProvider : IFieldTypeProvider
{
    public string Key => "phone.number";
    public string Category => "Phone";
    public string DisplayName => "Телефон";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        string? format = fieldOptions?.GetValueOrDefault("format") as string;
        return string.IsNullOrWhiteSpace(format) ? faker.Phone.PhoneNumber() : faker.Phone.PhoneNumber(format);
    }
}