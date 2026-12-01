using Autoszerelo.Contracts.Enums;

namespace Autoszerelo.Api.Services;

public class WorkHourEstimator : IWorkHourEstimator
{
    public decimal Estimate(JobCategory category, int carAgeYears, int severity, int openJobCount)
    {
        if (carAgeYears < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(carAgeYears), "Az autó kora nem lehet negatív.");
        }

        if (severity is < 1 or > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(severity), "A súlyosság 1 és 10 között lehet.");
        }

        if (openJobCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(openJobCount), "A munkák száma nem lehet negatív.");
        }

        return GetCategoryHours(category)
               * GetAgeWeight(carAgeYears)
               * GetSeverityWeight(severity)
               * GetLoadWeight(openJobCount);
    }

    private static decimal GetCategoryHours(JobCategory category) => category switch
    {
        JobCategory.Bodywork => 3m,
        JobCategory.Engine => 8m,
        JobCategory.Suspension => 6m,
        JobCategory.Brakes => 4m,
        _ => throw new ArgumentOutOfRangeException(nameof(category),
            category, "Ismeretlen kategória.")
    };

    private static decimal GetAgeWeight(int carAgeYears) => carAgeYears switch
    {
        < 5 => 0.5m,
        < 10 => 1.0m,
        < 20 => 1.5m,
        _ => 2.0m
    };

    private static decimal GetSeverityWeight(int severity) => severity switch
    {
        <= 2 => 0.2m,
        <= 4 => 0.4m,
        <= 7 => 0.6m,
        <= 9 => 0.8m,
        _ => 1.0m,
    };

    private static decimal GetLoadWeight(int openJobCount) => openJobCount switch
    {
        < 2 => 1.0m,
        < 5 => 1.2m,
        < 7 => 1.4m,
        _ => 2.0m,
    };
}
