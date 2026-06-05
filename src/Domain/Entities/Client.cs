namespace Scheduly.Domain.Entities;

public sealed class Client
{
    public Guid Id { get; private set; }
    public Guid ProfessionalId { get; private set; }
    public string Name { get; private set; }
    public string? Phone { get; private set; }
    public string? Email { get; private set; }
    public string? Notes { get; private set; }
    public bool IsArchived { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Client(Guid id, Guid professionalId, string name,
        string? phone, string? email, string? notes)
    {
        Id = id;
        ProfessionalId = professionalId;
        Name = name;
        Phone = phone;
        Email = email;
        Notes = notes;
        IsArchived = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        IsArchived = true;
    }

    private Client() { Name = null!; } // EF Core
}
