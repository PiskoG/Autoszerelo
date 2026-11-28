using System.ComponentModel.DataAnnotations;

namespace Autoszerelo.Contracts.Customers;

public class CustomerRequest
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    public string Name { get; set; } =  string.Empty;
    
    [Required(ErrorMessage = "A lakcím megadása köttelező.")]
    public string Address { get; set; } =  string.Empty;
    
    [Required(ErrorMessage = "Az email cím megadása kötelező.")]
    [EmailAddress(ErrorMessage = "Érvénytelen email formátum.")]
    public string Email { get; set; } =  string.Empty;
}