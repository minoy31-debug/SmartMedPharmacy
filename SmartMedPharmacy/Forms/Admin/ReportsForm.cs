using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Models;
using SmartMedPharmacy.Models.Interfaces;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Admin reporting screen. It keeps a list of <see cref="IReportGenerator"/> objects and a
/// drop-down to choose between them. When "Generate" is clicked it calls <c>.Generate()</c> on
/// whichever generator the user picked — without caring which concrete class it is. That is the
/// polymorphism the brief asks for, demonstrated in one place.
/// </summary>
public class ReportsForm : Form
{
    // The same list could hold any number of report types; the form treats them all the same.
    private readonly List<IReportGenerator> _generators = new()
    {
        new SalesReportGenerator(),
        new StockReportGenerator(),
        new CustomerOrderHistoryReportGenerator()
    };

    private readonly ComboBox _cboReport = new();
    private readonly DateTimePicker _dtFrom = new();
    private readonly DateTimePicker _dtTo = new();
    private readonly Label _lblReportTitle = new();
    private readonly Label _lblSummary = new();
    private readonly DataGridView _grid = new();

    public ReportsForm()
    {
        BuildUi();
        // Show the first report straight away so the screen isn't blank on open.
        Load += (_, _) => GenerateReport();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        _grid.Dock = DockStyle.Fill;
        UiTheme.StyleGrid(_grid);
        var gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 0, 20, 20), BackColor = UiTheme.Background };
        gridHost.Controls.Add(_grid);
        Controls.Add(gridHost);

        var header = new Panel { Dock = DockStyle.Top, Height = 180, BackColor = UiTheme.Background, Padding = new Padding(20, 16, 20, 0) };

        header.Controls.Add(new Label
        {
            Text = "Reports",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(20, 14)
        });

        // Report chooser + date range + Generate button.
        header.Controls.Add(new Label { Text = "Report:", AutoSize = true, Location = new Point(22, 66) });
        _cboReport.DropDownStyle = ComboBoxStyle.DropDownList;
        _cboReport.Location = new Point(90, 62);
        _cboReport.Size = new Size(220, 28);
        _cboReport.DataSource = _generators;
        _cboReport.DisplayMember = nameof(IReportGenerator.ReportName);
        header.Controls.Add(_cboReport);

        header.Controls.Add(new Label { Text = "From:", AutoSize = true, Location = new Point(330, 66) });
        _dtFrom.Format = DateTimePickerFormat.Short;
        _dtFrom.Location = new Point(380, 62);
        _dtFrom.Size = new Size(120, 28);
        _dtFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); // first of this month
        header.Controls.Add(_dtFrom);

        header.Controls.Add(new Label { Text = "To:", AutoSize = true, Location = new Point(520, 66) });
        _dtTo.Format = DateTimePickerFormat.Short;
        _dtTo.Location = new Point(550, 62);
        _dtTo.Size = new Size(120, 28);
        _dtTo.Value = DateTime.Now;
        header.Controls.Add(_dtTo);

        var btnGenerate = new Button { Text = "Generate", Location = new Point(690, 58), Size = new Size(130, 38) };
        UiTheme.StylePrimaryButton(btnGenerate);
        btnGenerate.Click += (_, _) => GenerateReport();
        header.Controls.Add(btnGenerate);

        var btnExport = new Button { Text = "Export CSV", Location = new Point(830, 58), Size = new Size(130, 38) };
        UiTheme.StyleSecondaryButton(btnExport);
        btnExport.Click += (_, _) => CsvExporter.Export(_grid, "report.csv");
        header.Controls.Add(btnExport);

        _lblReportTitle.Font = UiTheme.HeadingFont;
        _lblReportTitle.ForeColor = UiTheme.TextDark;
        _lblReportTitle.AutoSize = true;
        _lblReportTitle.Location = new Point(22, 110);
        header.Controls.Add(_lblReportTitle);

        _lblSummary.Font = UiTheme.BodyFont;
        _lblSummary.ForeColor = UiTheme.PrimaryDark;
        _lblSummary.AutoSize = true;
        _lblSummary.Location = new Point(22, 142);
        header.Controls.Add(_lblSummary);

        Controls.Add(header);
    }

    /// <summary>Runs the chosen report and shows its results in the grid.</summary>
    private void GenerateReport()
    {
        if (_cboReport.SelectedItem is not IReportGenerator generator)
            return;

        if (_dtFrom.Value.Date > _dtTo.Value.Date)
        {
            MessageBox.Show("The 'From' date cannot be after the 'To' date.", "Invalid date range",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // Polymorphism in action: we don't know (or care) which report class this is.
            ReportResult result = generator.Generate(_dtFrom.Value, _dtTo.Value);
            ShowResult(result);
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Builds the grid columns from the report's headers and fills in its rows.</summary>
    private void ShowResult(ReportResult result)
    {
        _lblReportTitle.Text = result.Title;
        _lblSummary.Text = result.Summary ?? "";

        _grid.DataSource = null;
        _grid.Columns.Clear();
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

        // One grid column per header. The first column is a little wider for names.
        for (int i = 0; i < result.Columns.Count; i++)
        {
            _grid.Columns.Add("col" + i, result.Columns[i]);
            _grid.Columns[i].Width = i == 0 ? 240 : 160;
            _grid.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        // Each row string is tab-separated; split it back into cells.
        foreach (string row in result.Rows)
            _grid.Rows.Add(row.Split('\t'));

        if (result.Rows.Count == 0)
            _lblSummary.Text += "   (no data for this selection)";
    }
}
