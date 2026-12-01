using Autoszerelo.Contracts.Enums;

namespace Autoszerelo.Api.Services;

public interface IWorkHourEstimator
{
    decimal Estimate(JobCategory category, int carAgeYears, int severity, int openJobCount);
}