using Scheduly.Domain.Repositories;
using Scheduly.Infrastructure.Data.Repositories;

namespace Scheduly.Architecture.Tests;

public class RepositoryTests
{
    [Fact]
    public void IRepository_T_interface_exists()
    {
        var interfaceType = typeof(IRepository<>);
        interfaceType.IsInterface.Should().BeTrue("IRepository<T> must be an interface");
        interfaceType.IsGenericTypeDefinition.Should().BeTrue("IRepository must be generic");
    }

    [Fact]
    public void IRepository_declares_GetByIdAsync()
    {
        var methods = typeof(IRepository<>).GetMethods();
        methods.Should().Contain(m =>
            m.Name == "GetByIdAsync" &&
            m.ReturnType.IsGenericType &&
            m.ReturnType.GetGenericTypeDefinition() == typeof(Task<>));
    }

    [Fact]
    public void IRepository_declares_ListAsync()
    {
        var methods = typeof(IRepository<>).GetMethods();
        methods.Should().Contain(m =>
            m.Name == "ListAsync" &&
            m.ReturnType.IsGenericType &&
            m.ReturnType.GetGenericTypeDefinition() == typeof(Task<>));
    }

    [Fact]
    public void IRepository_declares_AddAsync()
    {
        var methods = typeof(IRepository<>).GetMethods();
        methods.Should().Contain(m => m.Name == "AddAsync");
    }

    [Fact]
    public void IRepository_declares_Update()
    {
        var methods = typeof(IRepository<>).GetMethods();
        methods.Should().Contain(m => m.Name == "Update");
    }

    [Fact]
    public void IRepository_declares_Delete()
    {
        var methods = typeof(IRepository<>).GetMethods();
        methods.Should().Contain(m => m.Name == "Delete");
    }

    [Fact]
    public void EfRepository_implements_IRepository()
    {
        var repositoryType = typeof(EfRepository<>);
        var interfaceType = typeof(IRepository<>);

        repositoryType.GetInterfaces().Should().Contain(i =>
            i.IsGenericType && i.GetGenericTypeDefinition() == interfaceType,
            "EfRepository<T> must implement IRepository<T>");
    }

    [Fact]
    public void IRepository_lives_in_Domain_layer()
    {
        var interfaceType = typeof(IRepository<>);
        interfaceType.Assembly.GetName().Name.Should().Be("Scheduly.Domain",
            "IRepository<T> must be defined in Domain layer");
    }

    [Fact]
    public void EfRepository_lives_in_Infrastructure_layer()
    {
        var repositoryType = typeof(EfRepository<>);
        repositoryType.Assembly.GetName().Name.Should().Be("Scheduly.Infrastructure",
            "EfRepository<T> must be defined in Infrastructure layer");
    }
}
