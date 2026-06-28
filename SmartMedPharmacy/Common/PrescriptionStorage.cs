using System.IO;

namespace SmartMedPharmacy.Common;

/// <summary>
/// Handles where uploaded prescription files are kept. When a customer attaches a prescription,
/// we COPY their file into the app's own "PrescriptionUploads" folder and store that copy's path
/// in the database. This means the prescription is preserved even if the customer later moves or
/// deletes their original file — so an admin can always open it for verification.
/// </summary>
public static class PrescriptionStorage
{
    /// <summary>The folder (next to the running app) where prescription copies are stored.</summary>
    public static string FolderPath { get; } =
        Path.Combine(AppContext.BaseDirectory, "PrescriptionUploads");

    /// <summary>
    /// Copies the customer's chosen file into the uploads folder under a unique, safe name and
    /// returns the full path of the saved copy. Throws on file errors (handled by the caller).
    /// </summary>
    public static string Save(string sourceFilePath, int customerId)
    {
        Directory.CreateDirectory(FolderPath);

        string extension = Path.GetExtension(sourceFilePath);
        string baseName = MakeSafe(Path.GetFileNameWithoutExtension(sourceFilePath));
        // e.g. rx_5_20260622_143015_scan.pdf  — unique per customer + timestamp.
        string fileName = $"rx_{customerId}_{DateTime.Now:yyyyMMdd_HHmmss}_{baseName}{extension}";
        string destination = Path.Combine(FolderPath, fileName);

        File.Copy(sourceFilePath, destination, overwrite: true);
        return destination;
    }

    /// <summary>Removes characters that are not allowed in file names and trims the length.</summary>
    private static string MakeSafe(string name)
    {
        foreach (char invalid in Path.GetInvalidFileNameChars())
            name = name.Replace(invalid, '_');
        return name.Length > 30 ? name[..30] : name;
    }
}
