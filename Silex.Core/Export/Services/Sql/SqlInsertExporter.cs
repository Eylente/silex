using System.Text;
using Silex.Core.Export.Interfaces;
using Silex.Core.Generation.Models;

namespace Silex.Core.Export.Services.Sql;

public class SqlInsertExporter(ISqlDialect dialect)
{
    public byte[] Export(IReadOnlyList<TableGenerationResult> results, IReadOnlyList<TableSchema> schemas)
    {
        var sb = new StringBuilder();
        var schemaByName = schemas.ToDictionary(s => s.Name);

        foreach (var tableResult in results)
        {
            var successfulRows = tableResult.Rows.Where(r => r.Status == RowGenerationStatus.Success).ToList();
            if (successfulRows.Count == 0) continue;

            // Порядок колонок — из TableSchema, а не из ключей словаря Values:
            // порядок в Dictionary не гарантирован контрактом, схема — источник истины.
            var columnNames = schemaByName[tableResult.TableName].Columns.Select(c => c.Name).ToList();
            string columnList = string.Join(", ", columnNames.Select(dialect.QuoteIdentifier));
            string quotedTable = dialect.QuoteIdentifier(tableResult.TableName);

            foreach (var batch in successfulRows.Chunk(dialect.MaxRowsPerInsertBatch))
            {
                sb.Append($"INSERT INTO {quotedTable} ({columnList}) VALUES\n");

                var valueRows = batch.Select(row =>
                {
                    var values = columnNames.Select(col => dialect.FormatLiteral(row.Values![col]));
                    return $"({string.Join(", ", values)})";
                });

                sb.Append(string.Join(",\n", valueRows));
                sb.Append(";\n\n");
            }
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}