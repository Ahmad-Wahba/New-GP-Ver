using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class Guardian : BaseEntity
{
    public int PatientId { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Relationship { get; private set; } = string.Empty;

    // Navigation
    public Patient Patient { get; private set; } = null!;

    private Guardian() { }

    public static Guardian Create(
        int patientId, string firstName,
        string lastName, string phoneNumber, string relationship) =>
        new()
        {
            PatientId = patientId,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            Relationship = relationship
        };
}