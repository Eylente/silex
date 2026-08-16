using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

public class SystemSemverProvider : IFieldTypeProvider
{
    public string Key => "system.semver";
    public string Category => "System";
    public string DisplayName => "Версия (semver, напр. 1.4.2)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.System.Semver();
    }
}