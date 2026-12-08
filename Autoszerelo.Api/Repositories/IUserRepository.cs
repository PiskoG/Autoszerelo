using Autoszerelo.Api.Models;

namespace Autoszerelo.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetUserByUserNameAsync(string username);
}