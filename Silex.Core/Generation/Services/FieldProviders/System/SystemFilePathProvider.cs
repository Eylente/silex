using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

public class SystemFilePathProvider : IFieldTypeProvider
{
    public string Key => "system.file_path";
    public string Category => "System";
    public string DisplayName => "Путь к файлу";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
    Faker faker,
    IReadOnlyDictionary<string, object>? fieldOptions,
    IReadOnlyDictionary<string, object?> rowValuesSoFar) =>
        faker.System.FilePath();
}