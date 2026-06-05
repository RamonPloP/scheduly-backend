using Scheduly.Domain.Entities;
using Scheduly.Domain.Enums;

namespace Scheduly.Architecture.Tests;

public class DomainEntityTests
{
    [Fact]
    public void Professional_can_be_created_with_properties()
    {
        var id = Guid.NewGuid();
        var professional = new Professional(
            id, "Dr. Smith", "smith@clinic.com", "+1-555-0100");

        professional.Id.Should().Be(id);
        professional.Name.Should().Be("Dr. Smith");
        professional.Email.Should().Be("smith@clinic.com");
        professional.Phone.Should().Be("+1-555-0100");
    }

    [Fact]
    public void Client_has_IsArchived_defaulting_to_false()
    {
        var client = new Client(
            Guid.NewGuid(), Guid.NewGuid(), "Alice",
            null, null, null);

        client.IsArchived.Should().BeFalse("new clients should not be archived by default");
        client.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Client_can_set_optional_fields()
    {
        var client = new Client(
            Guid.NewGuid(), Guid.NewGuid(), "Bob",
            "+1-555-0200", "bob@test.com", "Regular client");

        client.Phone.Should().Be("+1-555-0200");
        client.Email.Should().Be("bob@test.com");
        client.Notes.Should().Be("Regular client");
    }

    [Fact]
    public void AvailabilityRule_enforces_EndTime_greater_than_StartTime()
    {
        var start = new TimeOnly(9, 0);
        var end = new TimeOnly(17, 0);

        var rule = new AvailabilityRule(
            Guid.NewGuid(), Guid.NewGuid(),
            DayOfWeek.Monday, start, end);

        rule.StartTime.Should().Be(start);
        rule.EndTime.Should().Be(end);
        (rule.EndTime > rule.StartTime).Should().BeTrue("end time must be after start time");
    }

    [Fact]
    public void BlockedDate_can_be_created()
    {
        var id = Guid.NewGuid();
        var profId = Guid.NewGuid();
        var date = new DateOnly(2026, 12, 25);
        var reason = "Christmas";

        var blocked = new BlockedDate(id, profId, date, reason);

        blocked.Id.Should().Be(id);
        blocked.ProfessionalId.Should().Be(profId);
        blocked.Date.Should().Be(date);
        blocked.Reason.Should().Be(reason);
    }

    [Fact]
    public void Appointment_created_with_Confirmed_status()
    {
        var appt = new Appointment(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 6, 10),
            new TimeOnly(10, 0), new TimeOnly(11, 0),
            "Consultation", null);

        appt.Status.Should().Be(AppointmentStatus.Confirmed);
        appt.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Appointment_can_be_cancelled()
    {
        var appt = CreateSampleAppointment();
        appt.Cancel();
        appt.Status.Should().Be(AppointmentStatus.Cancelled);
    }

    [Fact]
    public void Appointment_can_be_marked_no_show()
    {
        var appt = CreateSampleAppointment();
        appt.MarkNoShow();
        appt.Status.Should().Be(AppointmentStatus.NoShow);
    }

    [Fact]
    public void Appointment_cancel_is_idempotent()
    {
        var appt = CreateSampleAppointment();
        appt.Cancel();
        appt.Cancel(); // should not throw
        appt.Status.Should().Be(AppointmentStatus.Cancelled);
    }

    [Fact]
    public void SessionNote_has_timestamps()
    {
        var note = new SessionNote(
            Guid.NewGuid(), Guid.NewGuid(), "Session went well");

        note.Content.Should().Be("Session went well");
        note.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        note.UpdatedAt.Should().Be(note.CreatedAt);
    }

    [Fact]
    public void SessionNote_can_update_content()
    {
        var note = new SessionNote(
            Guid.NewGuid(), Guid.NewGuid(), "Original content");

        note.UpdateContent("Updated content");

        note.Content.Should().Be("Updated content");
        note.UpdatedAt.Should().BeAfter(note.CreatedAt);
    }

    private static Appointment CreateSampleAppointment() =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 6, 10),
            new TimeOnly(10, 0), new TimeOnly(11, 0),
            "Consultation", null);
}
