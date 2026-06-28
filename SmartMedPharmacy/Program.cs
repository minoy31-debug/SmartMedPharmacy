using SmartMedPharmacy.Data;
using SmartMedPharmacy.Forms;

namespace SmartMedPharmacy;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // --- Global safety net ---
        // Catch any unexpected error that wasn't handled closer to where it happened, and show a
        // friendly message instead of letting Windows show a crash dialog and close the app.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => ShowUnexpectedError(e.ExceptionObject as Exception);

        // Create/seed the SQLite database before any window opens. If this fails we show a
        // message instead of letting the app crash with a raw exception dialog.
        try
        {
            DbInitializer.Initialize();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "The application could not prepare its database and has to close.\n\n" + ex.Message,
                "SmartMed Pharmacy — startup error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        // The app starts at the login window. The login form opens the role-based shell on
        // success and reappears when the user logs out, so it stays alive for the whole session.
        Application.Run(new LoginForm());
    }

    /// <summary>Shows a friendly message for any error that slipped past the local try/catch blocks.</summary>
    private static void ShowUnexpectedError(Exception? ex)
    {
        MessageBox.Show(
            "Something went wrong and the action could not be completed.\n\n" +
            (ex?.Message ?? "Unknown error") +
            "\n\nThe application will keep running — please try again.",
            "Unexpected error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
