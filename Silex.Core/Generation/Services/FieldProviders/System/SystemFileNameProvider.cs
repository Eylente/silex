using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

public class SystemFileNameProvider : IFieldTypeProvider
{
    public string Key => "system.file_name";
    public string Category => "System";
    public string DisplayName => "Имя файла (случайное расширение)";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        return faker.System.FileName();
    }
}