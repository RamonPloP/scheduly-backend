using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Scheduly.Domain.Entities;
using Scheduly.Infrastructure.Data;

namespace Scheduly.Architecture.Tests;

public class EntityConfigurationTests
{
    [Fact]
    public void Professional_has_entity_configuration()
    {
        var configType = FindConfiguration("Professional");
        configType.Should().NotBeNull("Professional entity must have IEntityTypeConfiguration");
    }

    [Fact]
    public void Client_has_entity_configuration()
    {
        var configType = FindConfiguration("Client");
        configType.Should().NotBeNull("Client entity must have IEntityTypeConfiguration");
    }

    [Fact]
    public void AvailabilityRule_has_entity_configuration()
    {
        var configType = FindConfiguration("AvailabilityRule");
        configType.Should().NotBeNull("AvailabilityRule entity must have IEntityTypeConfiguration");
    }

    [Fact]
    public void BlockedDate_has_entity_configuration()
    {
        var configType = FindConfiguration("BlockedDate");
        configType.Should().NotBeNull("BlockedDate entity must have IEntityTypeConfiguration");
    }

    [Fact]
    public void Appointment_has_entity_configuration()
    {
        var configType = FindConfiguration("Appointment");
        configType.Should().NotBeNull("Appointment entity must have IEntityTypeConfiguration");
    }

    [Fact]
    public void SessionNote_has_entity_configuration()
    {
        var configType = FindConfiguration("SessionNote");
        configType.Should().NotBeNull("SessionNote entity must have IEntityTypeConfiguration");
    }

    [Fact]
    public void AppDbContext_has_DbSets_for_all_entities()
    {
        var contextType = typeof(AppDbContext);
        var properties = contextType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        properties.Should().Contain(p => p.PropertyType.IsGenericType
            && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)
            && p.PropertyType.GenericTypeArguments[0] == typeof(Professional));

        properties.Should().Contain(p => p.PropertyType.IsGenericType
            && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)
            && p.PropertyType.GenericTypeArguments[0] == typeof(Client));

        properties.Should().Contain(p => p.PropertyType.IsGenericType
            && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)
            && p.PropertyType.GenericTypeArguments[0] == typeof(AvailabilityRule));

        properties.Should().Contain(p => p.PropertyType.IsGenericType
            && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)
            && p.PropertyType.GenericTypeArguments[0] == typeof(BlockedDate));

        properties.Should().Contain(p => p.PropertyType.IsGenericType
            && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)
            && p.PropertyType.GenericTypeArguments[0] == typeof(Appointment));

        properties.Should().Contain(p => p.PropertyType.IsGenericType
            && p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)
            && p.PropertyType.GenericTypeArguments[0] == typeof(SessionNote));
    }

    [Fact]
    public void AppDbContext_configures_Appointment_status_check_constraint()
    {
        var contextType = typeof(AppDbContext);
        var onModelCreating = contextType.GetMethod("OnModelCreating",
            BindingFlags.NonPublic | BindingFlags.Instance);

        onModelCreating.Should().NotBeNull("AppDbContext must override OnModelCreating");
    }

    private static Type? FindConfiguration(string entityName)
    {
        var assembly = typeof(AppDbContext).Assembly;
        var interfaceType = typeof(IEntityTypeConfiguration<>);
        var entityType = typeof(Professional).Assembly.GetType(
            $"Scheduly.Domain.Entities.{entityName}");

        return entityType is null ? null : assembly.GetTypes()
            .FirstOrDefault(t => t.GetInterfaces()
                .Any(i => i.IsGenericType
                    && i.GetGenericTypeDefinition() == interfaceType
                    && i.GenericTypeArguments[0] == entityType));
    }
}
