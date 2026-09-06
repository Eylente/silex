using Silex.Core.Generation.Models;
using Silex.Core.Security.Services;

namespace Silex.Core.Export.Services;

public static class ExportValueResolver
{
    public static Dictionary<string, object?> ResolveExportValues(RowGenerationResult row, TableSchema table)
    {
        var result = new Dictionary<string, object?>();

        foreach (var column in table.Columns)
        {
            if (column.Hashing is { } hashing)
            {
                string plaintext = (string)row.Values![column.Name]!;
                var hasher = PasswordHasherFactory.Create(hashing.Algorithm, hashing.HasherSettings);
                var hashResult = hasher.Hash(plaintext);

                if (hashResult.SaltEmbeddedInHash)
                {
                    result[column.Name] = hashResult.Hash;
                }
                else
                {
                    result[column.Name] = hashResult.Hash;
                    result[$"{column.Name}_salt"] = hashResult.Salt;
                    result[$"{column.Name}_params"] = hashResult.ParametersJson;
                }
            }
            else
            {
                result[column.Name] = row.Values![column.Name];
            }
        }

        return result;
    }
}