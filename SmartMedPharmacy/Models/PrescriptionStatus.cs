namespace SmartMedPharmacy.Models;

/// <summary>
/// The review state of an uploaded prescription, set by an Admin during verification.
/// </summary>
public enum PrescriptionStatus
{
    /// <summary>Uploaded, awaiting admin review.</summary>
    Pending,

    /// <summary>Reviewed and accepted.</summary>
    Approved,

    /// <summary>Reviewed and rejected.</summary>
    Rejected
}
