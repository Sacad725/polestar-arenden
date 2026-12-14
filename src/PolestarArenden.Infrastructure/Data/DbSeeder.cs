using Microsoft.EntityFrameworkCore;
using PolestarArenden.Application.Auth;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Infrastructure.Data;

// Påhittad testdata. Körs bara om databasen är tom.
public static class DbSeeder
{
    // Samma påhittade testlösenord för alla testkonton (står i README).
    public const string TestPassword = "Test1234!";

    public static async Task SeedAsync(AppDbContext db, IPasswordService passwords)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        var molndal = new Workshop { Name = "Mölndal Bilservice", City = "Mölndal" };
        var vast = new Workshop { Name = "Bilverkstan Väst", City = "Göteborg" };
        db.Workshops.AddRange(molndal, vast);

        var users = new List<User>
        {
            new() { Email = "johan@molndal.example", Name = "Johan Berg", Role = Role.Workshop, Workshop = molndal },
            new() { Email = "lina@bilverkstanvast.example", Name = "Lina Karlsson", Role = Role.Workshop, Workshop = vast },
            new() { Email = "aisha@arenden.example", Name = "Aisha Hassan", Role = Role.Handler },
            new() { Email = "omar@arenden.example", Name = "Omar Nilsson", Role = Role.Handler },
            new() { Email = "charlie@arenden.example", Name = "Charlie Lind", Role = Role.TeamLead },
        };

        foreach (var user in users)
        {
            user.PasswordHash = passwords.Hash(user, TestPassword);
        }

        db.Users.AddRange(users);
        await db.SaveChangesAsync();
    }
}
