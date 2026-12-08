using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Autoszerelo.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
    {
        ArgumentNullException.ThrowIfNull(userRepository);
        ArgumentNullException.ThrowIfNull(passwordHasher);
        
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

   public async Task<User?> ValidateCredentialsAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var fh = await _userRepository.GetUserByUserNameAsync(username);
        if (fh is null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(fh, fh.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return fh;
    }
}