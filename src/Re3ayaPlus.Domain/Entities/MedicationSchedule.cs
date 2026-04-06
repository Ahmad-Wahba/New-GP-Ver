using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class MedicationSchedule : BaseEntity
{
    public int PatientId { get; private set; }
    public string MedicationName { get; private set; } = string.Empty;
    public string Dosage { get; private set; } = string.Empty;
    public string Frequency { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public string? Notes { get; private set; }
    public bool IsNotified { get; private set; } = false;

    // Navigation
    public Patient? Patient { get; private set; }

    private MedicationSchedule() { }

    public static MedicationSchedule Create(
        int patientId, string medicationName,
        string dosage, string frequency,
        DateTime startDate, DateTime? endDate, string? notes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(medicationName);

        return new MedicationSchedule
        {
            PatientId = patientId,
            MedicationName = medicationName,
            Dosage = dosage,
            Frequency = frequency,
            StartDate = startDate,
            EndDate = endDate,
            Notes = notes
        };
    }

    public void MarkNotified()
    {
        IsNotified = true;
        SetUpdatedAt();
    }
}