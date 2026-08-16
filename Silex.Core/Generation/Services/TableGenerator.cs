using Silex.Core.Generation.Models;

namespace Silex.Core.Generation.Services;

public class TableGenerationException(IReadOnlyList<SchemaValidationError> errors) : Exception(
    "Схема таблицы не прошла валидацию перед генерацией.")
{
    public IReadOnlyList<SchemaValidationError> Errors { get; } = errors;
}

public class TableGenerator(FieldTypeRegistry registry, GeneratedIdPool idPool, int? seed = null)
{
    private readonly SchemaValidator _validator = new(registry);

    public TableGenerationResult GenerateTable(TableSchema table)
    {
        var validationErrors = _validator.ValidateTable(table).ToList();

        foreach (var column in table.ForeignKeyColumns)
        {
            var fk = column.ForeignKey!;
            bool parentPoolEmpty = idPool.GetAvailableIds(fk.ParentTable, fk.ParentColumn).Count == 0;

            if (!fk.IsNullable && parentPoolEmpty)
            {
                validationErrors.Add(new SchemaValidationError(
                    column.Name,
                    $"Родительская таблица '{fk.ParentTable}' не сгенерировала ни одной строки, " +
                    $"а FK-колонка '{column.Name}' не допускает NULL."));
            }
        }

        if (validationErrors.Count > 0)
        {
            throw new TableGenerationException(validationErrors);
        }
        
        int? tableSeed = seed.HasValue ? seed.Value ^ StableHash.Compute(table.Name) : null;
        var rowGenerator = new RowGenerator(registry, idPool, tableSeed);
        var rows = new List<RowGenerationResult>(table.RowCount);
        var pkColumn = table.Columns.FirstOrDefault(c => c.IsPrimaryKey);

        for (int i = 0; i < table.RowCount; i++)
        {
            var result = rowGenerator.GenerateRow(i, table);
            rows.Add(result);

            if (result.Status == RowGenerationStatus.Success && pkColumn != null)
            {
                idPool.Register(table.Name, pkColumn.Name, result.Values![pkColumn.Name]!);
            }
        }

        int successCount = rows.Count(r => r.Status == RowGenerationStatus.Success);
        return new TableGenerationResult(table.Name, rows, successCount, rows.Count - successCount);
    }
}