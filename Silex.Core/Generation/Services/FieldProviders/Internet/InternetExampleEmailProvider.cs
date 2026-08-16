using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.Internet;

public class InternetExampleEmailProvider : IFieldTypeProvider
{
    public string Key => "internet.example_email";
    public string Category => "Internet";
    public string DisplayName => "Email (@example.com — безопасный для тестов)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.Internet.ExampleEmail();
    }
}