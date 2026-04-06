using Re3ayaPlus.Domain.Common;
using Re3ayaPlus.Domain.Enums;

namespace Re3ayaPlus.Domain.Entities;

public class Reservation : BaseEntity
{
    public int NurseId { get; private set; }
    public int PatientId { get; private set; }
    public ReservationStatus Status { get; private set; } = ReservationStatus.Pending;
    public DateTime ReservationDate { get; private set; }
    public string? Notes { get; private set; }

    // Navigation
    public Patient Patient { get; private set; } = null!;
    public Nurse Nurse { get; private set; } = null!;
    public Review? Review { get; private set; }

    private Reservation() { }

    public static Reservation Create(
        int nurseId, int patientId,
        DateTime reservationDate, string? notes)
    {
        if (reservationDate < DateTime.UtcNow)
            throw new ArgumentException("Reservation date cannot be in the past.");

        return new Reservation
        {
            NurseId = nurseId,
            PatientId = patientId,
            ReservationDate = reservationDate,
            Notes = notes
        };
    }

    public void Accept()
    {
        if (Status != ReservationStatus.Pending)
            throw new InvalidOperationException("Only pending reservations can be accepted.");
        Status = ReservationStatus.Accepted;
        SetUpdatedAt();
    }

    public void Reject()
    {
        if (Status != ReservationStatus.Pending)
            throw new InvalidOperationException("Only pending reservations can be rejected.");
        Status = ReservationStatus.Rejected;
        SetUpdatedAt();
    }

    public void Complete()
    {
        if (Status != ReservationStatus.Accepted)
            throw new InvalidOperationException("Only accepted reservations can be completed.");
        Status = ReservationStatus.Completed;
        SetUpdatedAt();
    }
}