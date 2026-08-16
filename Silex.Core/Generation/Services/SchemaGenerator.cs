using Silex.Core.Generation.Models;

namespace Silex.Core.Generation.Services;

public class SchemaGenerator(FieldTypeRegistry registry)
{
    public IReadOnlyList<TableGenerationResult> GenerateAll(IReadOnlyList<TableSchema> tables, int? seed = null)
    {
        var orderedTables = new SchemaGraphResolver().ResolveGenerationOrder(tables);

        var idPool = new GeneratedIdPool();
        var tableGenerator = new TableGenerator(registry, idPool, seed);

        return orderedTables.Select(tableGenerator.GenerateTable).ToList();
    }
}