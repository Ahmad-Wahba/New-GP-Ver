using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class PatientAddress : BaseEntity
{
    public int PatientId { get; private set; }
    public string Country { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;

    // Navigation
    public Patient Patient { get; private set; } = null!;

    private PatientAddress() { }

    public static PatientAddress Create(
        int patientId, string country,
        string city, string street) =>
        new()
        {
            PatientId = patientId,
            Country = country,
            City = city,
            Street = street
        };

    public void Update(string country, string city, string street)
    {
        Country = country;
        City = city;
        Street = street;
        SetUpdatedAt();
    }
}