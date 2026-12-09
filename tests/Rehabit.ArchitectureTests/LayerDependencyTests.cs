using NetArchTest.Rules;
using ArchTestResult = NetArchTest.Rules.TestResult;

namespace Rehabit.ArchitectureTests;

/// <summary>
/// Enforces the Clean Architecture dependency rule: dependencies only point inwards
/// (Api -> Infrastructure -> Application -> Domain).
/// </summary>
public class LayerDependencyTests
{
    private const string DomainNamespace = "Rehabit.Domain";
    private const string ApplicationNamespace = "Rehabit.Application";
    private const string InfrastructureNamespace = "Rehabit.Infrastructure";
    private const string ApiNamespace = "Rehabit.Api";

    [Fact]
    public void Domain_ShouldNotDependOnOtherLayers()
    {
        var result = Types.InAssembly(Domain.AssemblyReference.Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(ApplicationNamespace, InfrastructureNamespace, ApiNamespace)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrApi()
    {
        var result = Types.InAssembly(Application.AssemblyReference.Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNamespace, ApiNamespace)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnApi()
    {
        var result = Types.InAssembly(Infrastructure.AssemblyReference.Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    [Fact]
    public void Domain_ShouldNotDependOnEntityFrameworkOrAspNetCore()
    {
        var result = Types.InAssembly(Domain.AssemblyReference.Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    private static string FailingTypes(ArchTestResult result) =>
        $"Violating types: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
