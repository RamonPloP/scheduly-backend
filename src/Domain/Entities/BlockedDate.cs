namespace Scheduly.Domain.Entities;

public sealed class BlockedDate
{
    public Guid Id { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public DateOnly Date { get; private set; }
    public string Reason { get; private set; }

    public BlockedDate(Guid id, Guid professionalId, DateOnly date, string reason)
    {
        Id = id;
        ProfessionalId = professionalId;
        Date = date;
        Reason = reason;
    }

    private BlockedDate() { Reason = null!; } // EF Core
}
