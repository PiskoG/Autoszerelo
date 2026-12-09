using System.ComponentModel.DataAnnotations;

namespace Autoszerelo.Frontend.Models;

public class LoginForm
{
    [Required(ErrorMessage = "A felhasználó megadása kötelező.")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "A jelszó megadása kötelező.")]
    public string Password { get; set; } = string.Empty;
    
}