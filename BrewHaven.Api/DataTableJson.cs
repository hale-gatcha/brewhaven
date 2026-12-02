using System.Data;

namespace BrewHaven.Api;

/// <summary>Turns the repositories' DataTables into JSON-friendly rows (column name -> value).</summary>
public static class DataTableJson
{
    public static List<Dictionary<string, object?>> ToRows(this DataTable table) =>
        table.Rows.Cast<DataRow>()
            .Select(r => table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => r[c] is DBNull ? null : r[c]))
            .ToList();
}
