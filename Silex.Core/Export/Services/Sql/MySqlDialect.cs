using System.Globalization;
using Silex.Core.Export.Interfaces;

namespace Silex.Core.Export.Services.Sql;

public class MySqlDialect : ISqlDialect
{
    public string Name => "MySQL";
    public int MaxRowsPerInsertBatch => 1000;

    public string QuoteIdentifier(string identifier) => $"`{identifier}`";

    public string FormatLiteral(object? value) => value switch
    {
        null => "NULL",
        int or long => value.ToString()!,
        decimal or double => Convert.ToString(value, CultureInfo.InvariantCulture)!,
        bool b => b ? "1" : "0", // MySQL BOOLEAN — синоним TINYINT(1), 0/1
        DateTime dt => $"'{dt:yyyy-MM-dd HH:mm:ss}'",
        TimeSpan ts => $"'{ts}'",
        _ => $"'{value.ToString()!.Replace("\\", "\\\\").Replace("'", "\\'")}'" // MySQL: экранирование через backslash
    };
}