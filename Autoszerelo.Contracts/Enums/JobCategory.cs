using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Autoszerelo.Contracts.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum JobCategory
{
    [Display(Name = "Karosszéria")]Bodywork,
    [Display(Name = "Motor")]Engine,
    [Display(Name = "Futómű")]Suspension,
    [Display(Name = "Fékberendezés")]Brakes
}