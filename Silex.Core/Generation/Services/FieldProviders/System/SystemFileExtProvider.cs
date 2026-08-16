using Bogus;
using Silex.Core.Generation.Interfaces;

namespace Silex.Core.Generation.Services.FieldProviders.System;

/// <summary>
/// Расширение файла, соответствующее MIME-типу. Если в схеме есть колонка с MIME-типом,
/// укажите её имя в fieldOptions["mime_type_column"] — тогда расширение будет согласовано
/// с ней (напр. "image/png" → ".png"), а не сгенерировано независимо.
/// </summary>

public class SystemFileExtProvider : IFieldTypeProvider
{
    public string Key => "system.file_ext";
    public string Category => "System";
    public string DisplayName => "Расширение файла";

    public int? GetEstimatedValueSpaceSize(IReadOnlyDictionary<string, object>? fieldOptions) => null;

    public object Generate(
        Faker faker,
        IReadOnlyDictionary<string, object>? fieldOptions,
        IReadOnlyDictionary<string, object?> rowValuesSoFar)
    {
        string? sourceColumn = fieldOptions?.GetValueOrDefault("source_column") as string;
        string mimeType = sourceColumn != null && rowValuesSoFar.GetValueOrDefault(sourceColumn) is string m
            ? m
            : faker.System.MimeType();

        return faker.System.FileExt(mimeType);
    }
}