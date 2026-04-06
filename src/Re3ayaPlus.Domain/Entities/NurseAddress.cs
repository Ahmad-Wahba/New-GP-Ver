using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class NurseAddress : BaseEntity
{
    public int NurseId { get; private set; }
    public string Country { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;

    // Navigation
    public Nurse Nurse { get; private set; } = null!;

    private NurseAddress() { }

    public static NurseAddress Create(
        int nurseId, string country,
        string city, string street) =>
        new()
        {
            NurseId = nurseId,
            Country = country,
            City = city,
            Street = street
        };
}