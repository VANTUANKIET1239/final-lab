using Microsoft.EntityFrameworkCore;
using SampleRepo.Models;

namespace SampleRepo.Services;

public class UserService
{
    private readonly AppDbContext _db;
    public UserService(AppDbContext db) => _db = db;

    // email từ user input, string interpolation vào SQL raw → injection.
    public User? GetByEmail(string email)
    {
        var sql = $"SELECT * FROM Users WHERE Email = '{email}'";
        return _db.Users.FromSqlRaw(sql).FirstOrDefault();
    }
}
