using Autoszerelo.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Autoszerelo.Api.Data;

public static class UserSeeder
{
    private static readonly string[][] DemoUsers =
    {
        new[] { "admin", "Admin123!" },
        new[] { "szerelo", "Szerelo123!" },
    };

    public static void Seed(AppDbContext dbcontext, IPasswordHasher<User> pwHasher)
    {
        foreach (var user in DemoUsers)
        {
            var username = user[0];
            var pw = user[1];
            if (dbcontext.Users.Any(u => u.UserName == username))
            {
                continue;
            }

            var fh = new User { UserName = username };
            fh.PasswordHash = pwHasher.HashPassword(fh, pw);
            dbcontext.Users.Add(fh);


        }
        dbcontext.SaveChanges();
    }
    
}