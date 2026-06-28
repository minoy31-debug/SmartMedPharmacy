using System.Drawing;
using System.Windows.Forms;
using SmartMedPharmacy.Common;
using SmartMedPharmacy.Services;

namespace SmartMedPharmacy.Forms;

/// <summary>
/// The Super Admin screen for system-wide settings. For now it holds one setting: the
/// "expiry warning threshold" — how many days before its expiry date a medicine starts being
/// flagged as "expiring soon" on the dashboard and in notifications (Phases 7 and 10).
/// The value is stored in the Settings table via <see cref="SettingsService"/>.
/// </summary>
public class SystemSettingsForm : Form
{
    private readonly SettingsService _settings = new();
    private readonly NumericUpDown _numThreshold = new();

    public SystemSettingsForm()
    {
        BuildUi();
        LoadSettings();
    }

    private void BuildUi()
    {
        BackColor = UiTheme.Background;

        var title = new Label
        {
            Text = "System Settings",
            Font = UiTheme.TitleFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(40, 40)
        };
        Controls.Add(title);

        // A white "card" panel holding the setting.
        var card = new Panel
        {
            Location = new Point(40, 110),
            Size = new Size(720, 200),
            BackColor = UiTheme.Surface,
            BorderStyle = BorderStyle.FixedSingle
        };

        card.Controls.Add(new Label
        {
            Text = "Expiry warning threshold (days)",
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.TextDark,
            AutoSize = true,
            Location = new Point(24, 24)
        });
        card.Controls.Add(new Label
        {
            Text = "Medicines expiring within this many days are flagged as \"expiring soon\".",
            Font = UiTheme.BodyFont,
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(24, 58)
        });

        _numThreshold.Location = new Point(24, 96);
        _numThreshold.Size = new Size(120, 30);
        _numThreshold.Font = new Font("Segoe UI", 12F);
        _numThreshold.Minimum = 1;
        _numThreshold.Maximum = 365;
        card.Controls.Add(_numThreshold);

        var btnSave = new Button { Text = "Save Settings", Location = new Point(24, 140), Size = new Size(180, 42) };
        UiTheme.StylePrimaryButton(btnSave);
        btnSave.Click += (_, _) => SaveSettings();
        card.Controls.Add(btnSave);

        Controls.Add(card);
    }

    private void LoadSettings()
    {
        try
        {
            _numThreshold.Value = _settings.GetExpiryWarningDays();
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveSettings()
    {
        try
        {
            _settings.SetExpiryWarningDays((int)_numThreshold.Value);
            MessageBox.Show("Settings saved successfully.", "Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (DataAccessException ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
