namespace Silex.Core.Export.Interfaces;

public interface ISqlDialect
{
    string Name { get; }
    string QuoteIdentifier(string identifier);
    string FormatLiteral(object? value);
    int MaxRowsPerInsertBatch { get; }
}