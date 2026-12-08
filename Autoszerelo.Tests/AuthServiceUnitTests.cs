using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Api.Services;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using Xunit;

namespace Autoszerelo.Tests;

public class AuthServiceUnitTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher<User> _passwordHasher = Substitute.For<IPasswordHasher<User>>();
    private readonly AuthService _service;

    public AuthServiceUnitTests()
    {
        _service = new AuthService(_userRepository, _passwordHasher);
    }

    [Theory]
    [InlineData(PasswordVerificationResult.Success)]
    [InlineData(PasswordVerificationResult.SuccessRehashNeeded)]
    public async Task CorrectPassword_ValidateCredentialsAsync_ReturnsUser(PasswordVerificationResult verificationResult)
    {
        // Arrange
        var user = new User { Id = 1, UserName = "admin", PasswordHash = "hash" };
        _userRepository.GetUserByUserNameAsync("admin").Returns(user);
        _passwordHasher.VerifyHashedPassword(user, "hash", "Admin123!").Returns(verificationResult);

        // Act
        var result = await _service.ValidateCredentialsAsync("admin", "Admin123!");

        // Assert
        Assert.Same(user, result);
    }

    [Fact]
    public async Task WrongPassword_ValidateCredentialsAsync_ReturnsNull()
    {
        // Arrange
        var user = new User { Id = 1, UserName = "admin", PasswordHash = "hash" };
        _userRepository.GetUserByUserNameAsync("admin").Returns(user);
        _passwordHasher.VerifyHashedPassword(user, "hash", "rossz").Returns(PasswordVerificationResult.Failed);

        // Act
        var result = await _service.ValidateCredentialsAsync("admin", "rossz");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UnknownUser_ValidateCredentialsAsync_ReturnsNullWithoutCheckingPassword()
    {
        // Arrange
        _userRepository.GetUserByUserNameAsync("nincsilyen").Returns((User?)null);

        // Act
        var result = await _service.ValidateCredentialsAsync("nincsilyen", "barmi");

        // Assert
        Assert.Null(result);
        _passwordHasher.DidNotReceiveWithAnyArgs().VerifyHashedPassword(default!, default!, default!);
    }

    [Theory]
    [InlineData("", "jelszo")]
    [InlineData("   ", "jelszo")]
    [InlineData("admin", "")]
    public async Task EmptyCredentials_ValidateCredentialsAsync_ReturnsNullWithoutAccessingRepository(string UserName, string password)
    {
        // Act
        var result = await _service.ValidateCredentialsAsync(UserName, password);

        // Assert
        Assert.Null(result);
        Assert.Empty(_userRepository.ReceivedCalls());
    }

    [Fact]
    public void NullDependency_CreateAuthService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new AuthService(null!, _passwordHasher));
        Assert.Throws<ArgumentNullException>(() => new AuthService(_userRepository, null!));
    }
}