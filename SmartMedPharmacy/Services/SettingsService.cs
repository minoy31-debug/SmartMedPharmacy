using SmartMedPharmacy.Data;

namespace SmartMedPharmacy.Services;

/// <summary>
/// A friendly wrapper around <see cref="SettingsRepository"/> that exposes the app's settings
/// by name with the right type (e.g. the expiry-warning threshold as an int). Other parts of
/// the app (the dashboard, expiry notifications) read the threshold from here, so the value
/// lives in exactly one place.
/// </summary>
public class SettingsService
{
    /// <summary>The key used to store the "days before expiry to warn" threshold.</summary>
    public const string ExpiryWarningDaysKey = "ExpiryWarningDays";

    /// <summary>Used if the setting is missing or unreadable.</summary>
    public const int DefaultExpiryWarningDays = 30;

    private readonly SettingsRepository _repository;

    public SettingsService(SettingsRepository? repository = null)
    {
        _repository = repository ?? new SettingsRepository();
    }

    /// <summary>Returns the expiry-warning threshold in days (falls back to the default).</summary>
    public int GetExpiryWarningDays()
    {
        string? value = _repository.GetValue(ExpiryWarningDaysKey);
        return int.TryParse(value, out int days) && days > 0 ? days : DefaultExpiryWarningDays;
    }

    /// <summary>Saves a new expiry-warning threshold (in days).</summary>
    public void SetExpiryWarningDays(int days)
    {
        _repository.SetValue(ExpiryWarningDaysKey, days.ToString());
    }
}
