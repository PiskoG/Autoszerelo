using Autoszerelo.Api.Data;
using Autoszerelo.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Autoszerelo.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbcontext;

    public UserRepository(AppDbContext dbcontext)
    {
       _dbcontext = dbcontext;
    }

    public Task<User?> GetUserByUserNameAsync(string username)
    {
        return _dbcontext.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserName == username);
    }
}