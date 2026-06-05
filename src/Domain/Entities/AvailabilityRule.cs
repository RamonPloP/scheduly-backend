namespace Scheduly.Domain.Entities;

public sealed class AvailabilityRule
{
    public Guid Id { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    public AvailabilityRule(Guid id, Guid professionalId,
        DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        Id = id;
        ProfessionalId = professionalId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }

    private AvailabilityRule() { } // EF Core
}
