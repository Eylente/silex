using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetDomainNameProvider : IFieldTypeProvider
{
    public string Key => "internet.domain_name";
    public string Category => "Internet";
    public string DisplayName => "Домен (напр. example.com)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Internet.DomainName();
    }
}