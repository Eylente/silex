using Silex.Core.Generation.Interfaces;
using Silex.Core.Generation.Models;
using Silex.Core.Generation.Services;
using Silex.Core.Security.Interfaces;
using Silex.Core.Security.Models;
using Silex.Core.Security.Services;

namespace Silex.Core.Export.Services;

public static class TableExportPlanner
{
    public static IReadOnlyList<string> GetExportColumnNames(TableSchema table)
    {
        var names = new List<string>();

        foreach (var column in table.Columns)
        {
            if (WillSplitIntoRawFields(column.Hashing))
            {
                names.Add(column.Name);
                names.Add($"{column.Name}_salt");
                names.Add($"{column.Name}_params");
            }
            else
            {
                names.Add(column.Name);
            }
        }

        return names;
    }

    private static bool WillSplitIntoRawFields(PasswordHashingOptions? hashing)
    {
        if (hashing is null) return false;
        if (hashing.HasherSettings.OutputFormat != PasswordOutputFormat.RawFields) return false;

        // BCrypt/legacy-хэшеры игнорируют OutputFormat и всегда самодостаточны —
        // раздельные колонки для них не появляются, даже если RawFields выбран по ошибке.
        var hasher = PasswordHasherFactory.Create(hashing.Algorithm, hashing.HasherSettings);
        return hasher is IConfigurableOutputHasher;
    }
}