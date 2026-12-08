using Autoszerelo.Api.Models;

namespace Autoszerelo.Api.Services;

public interface IAuthService
{
    Task<User?> ValidateCredentialsAsync(string username, string password);
}