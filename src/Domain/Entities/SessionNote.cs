namespace Scheduly.Domain.Entities;

public sealed class SessionNote
{
    public Guid Id { get; private set; }
    public Guid AppointmentId { get; private set; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public SessionNote(Guid id, Guid appointmentId, string content)
    {
        Id = id;
        AppointmentId = appointmentId;
        Content = content;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public void UpdateContent(string newContent)
    {
        Content = newContent;
        UpdatedAt = DateTime.UtcNow;
    }

    private SessionNote() { Content = null!; } // EF Core
}
