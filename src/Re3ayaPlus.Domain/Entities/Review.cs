using Re3ayaPlus.Domain.Common;

namespace Re3ayaPlus.Domain.Entities;

public class Review : BaseEntity
{
    public int PatientId { get; private set; }
    public int NurseId { get; private set; }
    public int ReservationId { get; private set; }
    public int Rating { get; private set; }
    public string? Comment { get; private set; }

    // Navigation
    public Patient Patient { get; private set; } = null!;
    public Nurse Nurse { get; private set; } = null!;
    public Reservation Reservation { get; private set; } = null!;

    private Review() { }

    public static Review Create(
        int patientId, int nurseId,
        int reservationId, int rating, string? comment)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentOutOfRangeException(nameof(rating),
                "Rating must be between 1 and 5.");

        return new Review
        {
            PatientId = patientId,
            NurseId = nurseId,
            ReservationId = reservationId,
            Rating = rating,
            Comment = comment
        };
    }
}