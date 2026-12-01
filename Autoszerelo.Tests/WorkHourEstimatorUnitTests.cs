using Autoszerelo.Api.Services;
using Autoszerelo.Contracts.Enums;
using Xunit;

namespace Autoszerelo.Tests.Services;

public class WorkHourEstimatorUnitTests
{
    private readonly WorkHourEstimator _estimator = new();

    // Semleges értékek: ezeknél a szorzó pontosan 1
    private const int NeutralAge = 5;        // 5–9 év → 1.0
    private const int NeutralSeverity = 10;  // 10 → 1.0
    private const int NeutralLoad = 0;       // 0–1 munka → 1.0
    private const decimal BodyworkHours = 3m;

    public static TheoryData<JobCategory, decimal> CategoryHours => new()
    {
        { JobCategory.Bodywork, 3m },
        { JobCategory.Engine, 8m },
        { JobCategory.Suspension, 6m },
        { JobCategory.Brakes, 4m },
    };

    [Theory]
    [MemberData(nameof(CategoryHours))]
    public void Category_Estimate_UsesCategoryBaseHours(JobCategory category, decimal expectedHours)
    {
        var result = _estimator.Estimate(category, NeutralAge, NeutralSeverity, NeutralLoad);

        Assert.Equal(expectedHours, result);
    }

    public static TheoryData<int, decimal> AgeWeights => new()
    {
        { 0, 0.5m }, { 4, 0.5m },
        { 5, 1.0m }, { 9, 1.0m },
        { 10, 1.5m }, { 19, 1.5m },
        { 20, 2.0m }, { 60, 2.0m },
    };

    [Theory]
    [MemberData(nameof(AgeWeights))]
    public void CarAge_Estimate_AppliesAgeWeight(int carAgeYears, decimal expectedWeight)
    {
        var result = _estimator.Estimate(JobCategory.Bodywork, carAgeYears, NeutralSeverity, NeutralLoad);

        Assert.Equal(BodyworkHours * expectedWeight, result);
    }

    public static TheoryData<int, decimal> SeverityWeights => new()
    {
        { 1, 0.2m }, { 2, 0.2m },
        { 3, 0.4m }, { 4, 0.4m },
        { 5, 0.6m }, { 7, 0.6m },
        { 8, 0.8m }, { 9, 0.8m },
        { 10, 1.0m },
    };

    [Theory]
    [MemberData(nameof(SeverityWeights))]
    public void Severity_Estimate_AppliesSeverityWeight(int severity, decimal expectedWeight)
    {
        var result = _estimator.Estimate(JobCategory.Bodywork, NeutralAge, severity, NeutralLoad);

        Assert.Equal(BodyworkHours * expectedWeight, result);
    }

    public static TheoryData<int, decimal> LoadWeights => new()
    {
        { 0, 1.0m }, { 1, 1.0m },
        { 2, 1.2m }, { 4, 1.2m },
        { 5, 1.4m }, { 6, 1.4m },
        { 7, 2.0m }, { 25, 2.0m },
    };

    [Theory]
    [MemberData(nameof(LoadWeights))]
    public void OpenJobCount_Estimate_AppliesLoadWeight(int openJobCount, decimal expectedWeight)
    {
        var result = _estimator.Estimate(JobCategory.Bodywork, NeutralAge, NeutralSeverity, openJobCount);

        Assert.Equal(BodyworkHours * expectedWeight, result);
    }

    [Fact]
    public void AllFactors_Estimate_MultipliesAllWeights()
    {
        // Motor (8) * 12 éves (1.5) * súlyosság 6 (0.6) * 3 nyitott munka (1.2) = 8.64
        var result = _estimator.Estimate(JobCategory.Engine, 12, 6, 3);

        Assert.Equal(8.64m, result);
    }

    [Theory]
    [InlineData(-1, 5, 0, "carAgeYears")]
    [InlineData(5, 0, 0, "severity")]
    [InlineData(5, 11, 0, "severity")]
    [InlineData(5, 5, -1, "openJobCount")]
    public void InvalidInput_Estimate_ThrowsArgumentOutOfRangeException(
        int carAgeYears, int severity, int openJobCount, string expectedParamName)
    {
        var caughtException = Record.Exception(
            () => _estimator.Estimate(JobCategory.Engine, carAgeYears, severity, openJobCount));

        var exception = Assert.IsType<ArgumentOutOfRangeException>(caughtException);
        Assert.Equal(expectedParamName, exception.ParamName);
    }
}