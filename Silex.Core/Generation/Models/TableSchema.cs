namespace Silex.Core.Generation.Models;

public record TableSchema(string Name, int RowCount, IReadOnlyList<ColumnSpec> Columns)
{
    public IEnumerable<ColumnSpec> ForeignKeyColumns => Columns.Where(c => c.ForeignKey != null);
}