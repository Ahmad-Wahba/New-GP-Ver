using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class MedicalHistory : BaseEntity
{
    public int PatientId { get; private set; }
    public string? Diagnosis { get; private set; }
    public string? Symptoms { get; private set; }
    public DateTime? DateOfDiagnosis { get; private set; }
    public string? Medications { get; private set; }
    public string? Allergies { get; private set; }
    public string? ChronicDiseases { get; private set; }
    public string? FamilyHistory { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public Patient? Patient { get; private set; }

    private MedicalHistory() { }

    public static MedicalHistory Create(int patientId) =>
        new() { PatientId = patientId };

    public void Update(
        string? diagnosis, string? symptoms,
        DateTime? dateOfDiagnosis, string? medications,
        string? allergies, string? chronicDiseases,
        string? familyHistory, string? notes)
    {
        Diagnosis = diagnosis;
        Symptoms = symptoms;
        DateOfDiagnosis = dateOfDiagnosis;
        Medications = medications;
        Allergies = allergies;
        ChronicDiseases = chronicDiseases;
        FamilyHistory = familyHistory;
        Notes = notes;
        SetUpdatedAt();
    }
}