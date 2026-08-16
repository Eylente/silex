using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Address;

public class AddressZipCodeProvider : IFieldTypeProvider
{
    public string Key => "address.zip_code";
    public string Category => "Address";
    public string DisplayName => "Почтовый индекс";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        string? format = fieldOptions?.GetValueOrDefault("format") as string;
        return string.IsNullOrWhiteSpace(format) ? faker.Address.ZipCode() : faker.Address.ZipCode(format);
    }
}