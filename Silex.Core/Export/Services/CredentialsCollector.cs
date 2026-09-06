using Silex.Core.Generation.Models;

namespace Silex.Core.Export.Services;

public record CredentialEntry(string TableName, string ColumnName, string Identifier, string Plaintext);

public static class CredentialsCollector
{
    public static IReadOnlyList<CredentialEntry> Collect(
        IReadOnlyList<TableGenerationResult> results, IReadOnlyList<TableSchema> schemas)
    {
        var schemaByName = schemas.ToDictionary(s => s.Name);
        var entries = new List<CredentialEntry>();

        foreach (var tableResult in results)
        {
            var schema = schemaByName[tableResult.TableName];
            var hashedColumns = schema.Columns.Where(c => c.Hashing != null).ToList();
            if (hashedColumns.Count == 0) continue;

            var pkColumn = schema.Columns.FirstOrDefault(c => c.IsPrimaryKey);

            foreach (var row in tableResult.Rows.Where(r => r.Status == RowGenerationStatus.Success))
            {
                foreach (var column in hashedColumns)
                {
                    string identifierColumn = column.Hashing!.IdentifierColumn ?? pkColumn?.Name ?? column.Name;
                    string identifier = row.Values![identifierColumn]?.ToString() ?? string.Empty;
                    string plaintext = (string)row.Values[column.Name]!;

                    entries.Add(new CredentialEntry(tableResult.TableName, column.Name, identifier, plaintext));
                }
            }
        }

        return entries;
    }
}