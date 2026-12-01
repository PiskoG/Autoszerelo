using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Autoszerelo.Contracts.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JobStatus
{
    [Display(Name="Felvett Munka")] Recorded = 0,
    [Display(Name="Folyamatában")] InProgress = 1,
    [Display(Name="Kész")] Completed = 2
 
}