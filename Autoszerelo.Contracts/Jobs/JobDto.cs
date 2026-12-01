using Autoszerelo.Contracts.Enums;

namespace Autoszerelo.Contracts.Jobs;

public class JobDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int ManufacturingYear { get; set; }
    public JobCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Severity { get; set; }
    public string? RepairLog { get; set; }
    public JobStatus Status { get; set; }
    public decimal EstimatedHours { get; set; }
}