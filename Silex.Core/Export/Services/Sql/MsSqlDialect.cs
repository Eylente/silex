using System.Globalization;
using Silex.Core.Export.Interfaces;

namespace Silex.Core.Export.Services.Sql;

public class MsSqlDialect : ISqlDialect
{
    public string Name => "MS SQL Server";
    public int MaxRowsPerInsertBatch => 1000; // предел VALUES-строк в одном INSERT у MSSQL

    public string QuoteIdentifier(string identifier) => $"[{identifier}]";

    public string FormatLiteral(object? value) => value switch
    {
        null => "NULL",
        int or long => value.ToString()!,
        decimal or double => Convert.ToString(value, CultureInfo.InvariantCulture)!,
        bool b => b ? "1" : "0", // у MSSQL нет TRUE/FALSE, только BIT (0/1)
        DateTime dt => $"'{dt:yyyy-MM-dd HH:mm:ss}'",
        TimeSpan ts => $"'{ts}'",
        _ => $"N'{value.ToString()!.Replace("'", "''")}'" // N-префикс — юникодная строка (NVARCHAR)
    };
}