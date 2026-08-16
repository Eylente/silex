using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetDomainSuffixProvider : IFieldTypeProvider
{
    public string Key => "internet.domain_suffix";
    public string Category => "Internet";
    public string DisplayName => "Доменная зона (.com/.net/.org)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Internet.DomainSuffix();
    }
}