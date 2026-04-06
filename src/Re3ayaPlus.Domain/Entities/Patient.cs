using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class Patient : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Gender { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; }
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string? UserId { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    // Navigation
    public PatientAddress? Address { get; private set; }
    public MedicalHistory? MedicalHistory { get; private set; }
    public IReadOnlyCollection<Reservation> Reservations { get; private set; } = [];
    public IReadOnlyCollection<MedicationSchedule> Medications { get; private set; } = [];
    public IReadOnlyCollection<Guardian> Guardians { get; private set; } = [];

    // EF needs this
    private Patient() { }
    /*Factory method for creating a new patient حتى لو برايفت عشان EF يقدر ينشئه من الداتا بيز بيستخدم الريفلكشن عشان كده لازم يكون فيه كونستركتور برايفت فاضي وفي نفس الوقت ما نكسرش مبدا Domain-Driven Design اللي بيقول ان الكائنات لازم تكون مسؤولة عن حالتها الخاصة وتتحكم في كيفية إنشائها وتحديثها، عشان كده بنستخدم Factory Method اللي هو Create في الحالة دي عشان نضمن ان كل الحقول المطلوبة متعبيين بشكل صحيح قبل ما يتم إنشاء الكائن. */

    public static Patient Create(
        string firstName, string lastName,
        string gender, DateTime dateOfBirth,
        string phoneNumber, string email,
        string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        return new Patient
        {
            FirstName = firstName,
            LastName = lastName,
            Gender = gender,
            DateOfBirth = dateOfBirth,
            PhoneNumber = phoneNumber,
            Email = email,
            UserId = userId
        };
    }

    public void UpdateContact(string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);
        PhoneNumber = phoneNumber;
        SetUpdatedAt();
    }
}