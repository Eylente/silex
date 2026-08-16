using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetEmailProvider : IFieldTypeProvider
{
    public string Key => "internet.email";
    public string Category => "Internet";
    public string DisplayName => "Email";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        string? domain = fieldOptions?.GetValueOrDefault("domain") as string;

        return string.IsNullOrWhiteSpace(domain)
            ? faker.Internet.Email()
            : faker.Internet.Email(provider: domain);
    }
}