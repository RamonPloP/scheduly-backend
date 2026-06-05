namespace Scheduly.Domain.Entities;

public sealed class Professional
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string Phone { get; private set; }

    public Professional(Guid id, string name, string email, string phone)
    {
        Id = id;
        Name = name;
        Email = email;
        Phone = phone;
    }

    private Professional() { Name = null!; Email = null!; Phone = null!; } // EF Core
}
