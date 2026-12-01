using Autoszerelo.Api.Models;
using Autoszerelo.Contracts.Jobs;

namespace Autoszerelo.Api.Mappers;

public static class JobMappers
{
    public static Job ToEntity(this JobRequest request) =>
        new()
        {
            CustomerId = request.CustomerId,
            LicensePlate = request.LicensePlate,
            ManufacturingYear = request.ManufacturingYear,
            Category = request.Category,
            Description = request.Description,
            Severity = request.Severity,
            RepairLog = request.RepairLog,
            Status = request.Status
            
        };

    public static JobDto ToDto(this Job entity) =>
        new()
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            CustomerName = entity.Customer?.Name ?? string.Empty,
            LicensePlate = entity.LicensePlate,
            ManufacturingYear = entity.ManufacturingYear,
            Category = entity.Category,
            Description = entity.Description,
            Severity = entity.Severity,
            RepairLog = entity.RepairLog,
            Status = entity.Status,
            EstimatedHours = entity.EstimatedHours
        };
    
    public static List<JobDto> ToDto(this List<Job> entities) =>
        entities.Select(entity => entity.ToDto()).ToList();
}