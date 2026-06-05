using Scheduly.Domain.Enums;

namespace Scheduly.Domain.Entities;

public sealed class Appointment
{
    public Guid Id { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public Guid ClientId { get; private set; }
    public DateOnly Date { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }
    public AppointmentStatus Status { get; private set; }
    public string? Service { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Appointment(Guid id, Guid professionalId, Guid clientId,
        DateOnly date, TimeOnly startTime, TimeOnly endTime,
        string? service, string? notes)
    {
        Id = id;
        ProfessionalId = professionalId;
        ClientId = clientId;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        Status = AppointmentStatus.Confirmed;
        Service = service;
        Notes = notes;
        CreatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == AppointmentStatus.Confirmed)
            Status = AppointmentStatus.Cancelled;
        // Idempotent: if already Cancelled or NoShow, do nothing
    }

    public void MarkNoShow()
    {
        if (Status == AppointmentStatus.Confirmed)
            Status = AppointmentStatus.NoShow;
        // Idempotent: if already NoShow or Cancelled, do nothing
    }

    private Appointment() { Status = default; } // EF Core
}
