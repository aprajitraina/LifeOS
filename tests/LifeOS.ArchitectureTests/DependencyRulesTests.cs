using System.Reflection;
using BuildingBlocks.Domain;
using Analytics.Application;
using Analytics.Domain;
using Analytics.Infrastructure;
using Expenses.Application;
using Expenses.Domain;
using Expenses.Infrastructure;
using Habits.Application;
using Habits.Domain;
using Habits.Infrastructure;
using Identity.Application;
using Identity.Domain;
using Identity.Infrastructure;
using Learning.Application;
using Learning.Domain;
using Learning.Infrastructure;
using NetArchTest.Rules;
using YouTube.Application;
using YouTube.Domain;
using YouTube.Infrastructure;

namespace LifeOS.ArchitectureTests;

/// <summary>
/// Executable architecture rules for the modular monolith using NetArchTest.
/// </summary>
public sealed class DependencyRulesTests
{
    private static readonly string[] ModuleAssemblyNames =
    [
        "Identity.Domain",
        "Identity.Application",
        "Identity.Infrastructure",
        "Habits.Domain",
        "Habits.Application",
        "Habits.Infrastructure",
        "Learning.Domain",
        "Learning.Application",
        "Learning.Infrastructure",
        "Expenses.Domain",
        "Expenses.Application",
        "Expenses.Infrastructure",
        "YouTube.Domain",
        "YouTube.Application",
        "YouTube.Infrastructure",
        "Analytics.Domain",
        "Analytics.Application",
        "Analytics.Infrastructure",
    ];

    private static readonly Assembly[] DomainAssemblies =
    [
        typeof(IdentityDomainAnchor).Assembly,
        typeof(HabitsDomainAnchor).Assembly,
        typeof(LearningDomainAnchor).Assembly,
        typeof(ExpensesDomainAnchor).Assembly,
        typeof(YouTubeDomainAnchor).Assembly,
        typeof(AnalyticsDomainAnchor).Assembly,
    ];

    private static readonly Assembly[] ApplicationAssemblies =
    [
        typeof(IdentityApplicationAnchor).Assembly,
        typeof(HabitsApplicationAnchor).Assembly,
        typeof(LearningApplicationAnchor).Assembly,
        typeof(ExpensesApplicationAnchor).Assembly,
        typeof(YouTubeApplicationAnchor).Assembly,
        typeof(AnalyticsApplicationAnchor).Assembly,
    ];

    private static readonly Assembly[] InfrastructureAssemblies =
    [
        typeof(IdentityInfrastructureAnchor).Assembly,
        typeof(HabitsInfrastructureAnchor).Assembly,
        typeof(LearningInfrastructureAnchor).Assembly,
        typeof(ExpensesInfrastructureAnchor).Assembly,
        typeof(YouTubeInfrastructureAnchor).Assembly,
        typeof(AnalyticsInfrastructureAnchor).Assembly,
    ];

    private static string OwnPrefix(Assembly assembly)
    {
        var name = assembly.GetName().Name ?? string.Empty;
        return name.Split('.')[0];
    }

    private static string[] ForbiddenForDomain(Assembly assembly)
    {
        var prefix = OwnPrefix(assembly);
        return ModuleAssemblyNames
            .Where(n => !n.StartsWith($"{prefix}.", StringComparison.Ordinal))
            .Append($"{prefix}.Application")
            .Append($"{prefix}.Infrastructure")
            .Append("LifeOS.API")
            .Append("BuildingBlocks.Application")
            .Append("BuildingBlocks.Infrastructure")
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private static string[] ForbiddenForApplication(Assembly assembly)
    {
        var prefix = OwnPrefix(assembly);
        return ModuleAssemblyNames
            .Where(n => !n.StartsWith($"{prefix}.", StringComparison.Ordinal))
            .Append($"{prefix}.Infrastructure")
            .Append("LifeOS.API")
            .Append("BuildingBlocks.Infrastructure")
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private static string[] ForbiddenForInfrastructure(Assembly assembly)
    {
        var prefix = OwnPrefix(assembly);
        return ModuleAssemblyNames
            .Where(n => !n.StartsWith($"{prefix}.", StringComparison.Ordinal))
            .Append("LifeOS.API")
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    private static void AssertSuccessful(TestResult result)
    {
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void BuildingBlocks_domain_does_not_reference_application_infrastructure_or_api()
    {
        var assembly = typeof(BuildingBlocksDomainMarker).Assembly;
        var forbidden = new[]
        {
            "BuildingBlocks.Application",
            "BuildingBlocks.Infrastructure",
            "LifeOS.API",
        };
        var result = Types.InAssembly(assembly).Should().NotHaveDependencyOnAny(forbidden).GetResult();
        AssertSuccessful(result);
    }

    [Fact]
    public void Domain_assemblies_must_not_reference_forbidden_layers_or_other_modules()
    {
        foreach (var assembly in DomainAssemblies)
        {
            var result = Types.InAssembly(assembly).Should().NotHaveDependencyOnAny(ForbiddenForDomain(assembly)).GetResult();
            AssertSuccessful(result);
        }
    }

    [Fact]
    public void Application_assemblies_must_not_reference_infrastructure_or_api_or_other_modules()
    {
        foreach (var assembly in ApplicationAssemblies)
        {
            var result = Types.InAssembly(assembly).Should().NotHaveDependencyOnAny(ForbiddenForApplication(assembly)).GetResult();
            AssertSuccessful(result);
        }
    }

    [Fact]
    public void Infrastructure_assemblies_must_not_reference_api_or_foreign_modules()
    {
        foreach (var assembly in InfrastructureAssemblies)
        {
            var result = Types.InAssembly(assembly).Should().NotHaveDependencyOnAny(ForbiddenForInfrastructure(assembly)).GetResult();
            AssertSuccessful(result);
        }
    }
}
