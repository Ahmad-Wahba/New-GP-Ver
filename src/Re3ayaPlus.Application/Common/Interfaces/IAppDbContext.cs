using Microsoft.EntityFrameworkCore;
using Re3ayaPlus.Domain.Entities;

namespace Re3ayaPlus.Application.Common.Interfaces;

public interface IAppDbContext
{
	DbSet<Patient> Patients { get; }
	DbSet<Nurse> Nurses { get; }
	DbSet<Reservation> Reservations { get; }
	DbSet<Review> Reviews { get; }
	DbSet<MedicalHistory> MedicalHistories { get; }
	DbSet<MedicationSchedule> MedicationSchedules { get; }
	DbSet<ChatMessage> ChatMessages { get; }
	DbSet<Guardian> Guardians { get; }
	DbSet<PatientAddress> PatientAddresses { get; }
	DbSet<NurseAddress> NurseAddresses { get; }

	Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}	