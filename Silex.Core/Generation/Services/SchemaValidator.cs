using Silex.Core.Generation.Models;

namespace Silex.Core.Generation.Services;

public class SchemaValidator(FieldTypeRegistry registry)
{
    public IReadOnlyList<SchemaValidationError> ValidateTable(TableSchema table)
    {
        var errors = new List<SchemaValidationError>();
        var seenColumnNames = new HashSet<string>();

        foreach (var column in table.Columns)
        {
            if (column.FieldOptions?.GetValueOrDefault("source_column") is string sourceColumn
                && !seenColumnNames.Contains(sourceColumn))
            {
                errors.Add(new SchemaValidationError(
                    column.Name,
                    $"Поле '{column.Name}' ссылается на поле '{sourceColumn}', которое должно быть " +
                    $"объявлено раньше в схеме таблицы."));
            }
            
            if (column.ForeignKey != null) continue; // FK валидируется отдельно, на уровне TableGenerator
            if (!column.GenerationOptions.IsUnique) continue;

            var provider = registry.Get(column.ProviderKey);
            int? spaceSize = provider.GetEstimatedValueSpaceSize(column.FieldOptions);

            if (spaceSize is { } size && size < table.RowCount)
            {
                errors.Add(new SchemaValidationError(
                    column.Name,
                    $"Поле '{column.Name}' помечено как уникальное, но пространство значений " +
                    $"({size}) меньше количества строк ({table.RowCount})."));
            }
            
            seenColumnNames.Add(column.Name);
        }

        return errors;
    }
}