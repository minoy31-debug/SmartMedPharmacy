namespace SmartMedPharmacy.Models;

/// <summary>
/// A prescription document a customer uploads when ordering a medicine that legally requires
/// one. An Admin later reviews it and either approves or rejects it; the result is recorded
/// in <see cref="Status"/> together with which admin verified it.
/// </summary>
public class Prescription
{
    public int Id { get; set; }
    public int CustomerId { get; set; }

    /// <summary>The order line this prescription is attached to, if any.</summary>
    public int? OrderItemId { get; set; }

    /// <summary>Path to the uploaded prescription file on disk.</summary>
    public string FilePath { get; set; } = string.Empty;

    public DateTime UploadedDate { get; set; } = DateTime.Now;

    /// <summary>Current review state. See <see cref="PrescriptionStatus"/>.</summary>
    public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;

    /// <summary>The id of the admin who reviewed it (null until reviewed).</summary>
    public int? VerifiedByAdminId { get; set; }

    /// <summary>Marks the prescription approved and records the reviewing admin.</summary>
    public void Approve(int adminId)
    {
        Status = PrescriptionStatus.Approved;
        VerifiedByAdminId = adminId;
    }

    /// <summary>Marks the prescription rejected and records the reviewing admin.</summary>
    public void Reject(int adminId)
    {
        Status = PrescriptionStatus.Rejected;
        VerifiedByAdminId = adminId;
    }
}
