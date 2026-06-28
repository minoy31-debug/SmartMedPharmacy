using System.Text;
using System.Windows.Forms;

namespace SmartMedPharmacy.Common;

/// <summary>
/// Exports the rows currently shown in a DataGridView to a .csv file (which opens directly in
/// Excel). The user chooses where to save it. All file work is wrapped in try/catch so a bad
/// path or a locked file shows a friendly message instead of crashing.
/// </summary>
public static class CsvExporter
{
    /// <summary>
    /// Prompts for a save location and writes the grid's visible columns and rows as CSV.
    /// </summary>
    public static void Export(DataGridView grid, string suggestedFileName)
    {
        if (grid.Columns.Count == 0)
        {
            MessageBox.Show("There is nothing to export yet.", "Export to CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export to CSV",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            FileName = suggestedFileName
        };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var builder = new StringBuilder();

            // Header row — only visible columns, in display order.
            var visibleColumns = grid.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();
            builder.AppendLine(string.Join(",", visibleColumns.Select(c => Escape(c.HeaderText))));

            // Data rows.
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow) continue;
                var cells = visibleColumns.Select(c => Escape(row.Cells[c.Index].Value?.ToString() ?? ""));
                builder.AppendLine(string.Join(",", cells));
            }

            File.WriteAllText(dialog.FileName, builder.ToString(), Encoding.UTF8);

            MessageBox.Show($"Exported {grid.Rows.Count} row(s) to:\n{dialog.FileName}", "Export complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Could not save the file (it may be open in another program, or the location is read-only).\n\n" + ex.Message,
                "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Wraps a value in quotes if it contains a comma, quote, or line break.</summary>
    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}
