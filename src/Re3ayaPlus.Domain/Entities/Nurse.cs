using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class Nurse : BaseEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public int Experience { get; private set; }
    public string Specialty { get; private set; } = string.Empty;
    public bool IsAvailable { get; private set; } = true;
    public string? UserId { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    // Navigation
    public NurseAddress? Address { get; private set; }
    public IReadOnlyCollection<Reservation> Reservations { get; private set; } = [];
    public IReadOnlyCollection<Review> Reviews { get; private set; } = [];

    private Nurse() { }

    public static Nurse Create(
        string firstName, string lastName,
        string phoneNumber, string email,
        int experience, string specialty,
        string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        if (experience < 0 || experience > 40)
            throw new ArgumentOutOfRangeException(nameof(experience),
                "Experience must be between 0 and 40 years.");

        return new Nurse
        {
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phoneNumber,
            Email = email,
            Experience = experience,
            Specialty = specialty,
            UserId = userId
        };
    }

    public void SetAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
        SetUpdatedAt();
    }

    public void UpdateProfile(string phoneNumber, string specialty, int experience)
    {
        PhoneNumber = phoneNumber;
        Specialty = specialty;
        Experience = experience;
        SetUpdatedAt();
    }
}