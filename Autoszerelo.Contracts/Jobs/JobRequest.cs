using System.ComponentModel.DataAnnotations;
using Autoszerelo.Contracts.Enums;
using Microsoft.Extensions.Options;

namespace Autoszerelo.Contracts.Jobs;

public class JobRequest : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Válasz ügyfelet")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "A rendszám megadása kötelező")]
    [RegularExpression("^[A-Z]{3}-[0-9]{3}$",
        ErrorMessage = "A rendszám formátuma: ABC-123 (nagybetűk, kötőjel, számok).")]
    public string LicensePlate { get; set; } = string.Empty;

    [Range(1950, 2027, ErrorMessage = "A gyártási év nem lehet 1900-nál kisebb.")]
    public int ManufacturingYear { get; set; } = DateTime.Now.Year;

    [EnumDataType(typeof(JobCategory), ErrorMessage = "Érvénytelen kategória.")]
    public JobCategory Category { get; set; }

    [Required(ErrorMessage = "A hiba leírása kötelező.")]
    public string Description { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "A súlyosság 1 és 10 között lehet.")]
    public int Severity { get; set; } = 1;

    public string? RepairLog { get; set; }

    [EnumDataType(typeof(JobStatus), ErrorMessage = "Érvénytelen állapot")]
    public JobStatus Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ManufacturingYear > DateTime.Now.Year)
        {
            yield return new ValidationResult(
                $"A gyártási év nem lehet későbbi, mint {DateTime.Now.Year}.",
                new[] { nameof(ManufacturingYear) });
        }

        if (Status == JobStatus.Completed && string.IsNullOrWhiteSpace(RepairLog))
        {
            yield return new ValidationResult("Befejezett állapothoz ki kell tölteni a javítási naplót.",
                new[]{nameof(RepairLog)});
        }
    }
}