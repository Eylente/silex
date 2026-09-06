using ClosedXML.Excel;
using Silex.Core.Generation.Models;

namespace Silex.Core.Export.Services.Excel;

public class ExcelExporter
{
    public byte[] Export(IReadOnlyList<TableGenerationResult> results, IReadOnlyList<TableSchema> schemas)
    {
        var schemaByName = schemas.ToDictionary(s => s.Name);
        using var workbook = new XLWorkbook();

        foreach (var tableResult in results)
        {
            var schema = schemaByName[tableResult.TableName]; // ← была не объявлена
            var successfulRows = tableResult.Rows.Where(r => r.Status == RowGenerationStatus.Success).ToList();
            var columnNames = TableExportPlanner.GetExportColumnNames(schema);

            var sheet = workbook.Worksheets.Add(SanitizeSheetName(tableResult.TableName));

            for (int col = 0; col < columnNames.Count; col++)
            {
                sheet.Cell(1, col + 1).Value = columnNames[col];
                sheet.Cell(1, col + 1).Style.Font.Bold = true;
            }

            for (int rowIndex = 0; rowIndex < successfulRows.Count; rowIndex++)
            {
                var row = successfulRows[rowIndex];
                var exportValues = ExportValueResolver.ResolveExportValues(row, schema);

                for (int col = 0; col < columnNames.Count; col++)
                {
                    object? value = exportValues[columnNames[col]]; // ← индексатор по имени колонки, не по int
                    SetCellValue(sheet.Cell(rowIndex + 2, col + 1), value);
                }
            }

            sheet.Columns().AdjustToContents();
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void SetCellValue(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                cell.Value = string.Empty;
                break;
            case int i:
                cell.Value = i;
                break;
            case long l:
                cell.Value = l;
                break;
            case decimal dec:
                cell.Value = dec;
                break;
            case double d:
                cell.Value = d;
                break;
            case bool b:
                cell.Value = b;
                break;
            case DateTime dt:
                cell.Value = dt;
                break;
            default:
                cell.Value = value.ToString();
                break;
        }
    }

    private static string SanitizeSheetName(string tableName)
    {
        string sanitized = string.Concat(tableName.Select(c => "[]:*?/\\".Contains(c) ? '_' : c));
        return sanitized.Length > 31 ? sanitized[..31] : sanitized;
    }
}