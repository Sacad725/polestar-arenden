using Microsoft.EntityFrameworkCore;
using PolestarArenden.Application.Auth;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.Infrastructure.Data;

// Påhittad testdata. Varje del körs bara om den tabellen är tom.
public static class DbSeeder
{
    // Samma påhittade testlösenord för alla testkonton (står i README).
    public const string TestPassword = "Test1234!";

    public static async Task SeedAsync(AppDbContext db, IPasswordService passwords)
    {
        await SeedUsersAsync(db, passwords);
        await SeedCasesAsync(db);
    }

    private static async Task SeedUsersAsync(AppDbContext db, IPasswordService passwords)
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

    private static async Task SeedCasesAsync(AppDbContext db)
    {
        if (await db.ClaimCases.AnyAsync())
        {
            return;
        }

        var johan = await db.Users.SingleAsync(u => u.Email == "johan@molndal.example");
        var lina = await db.Users.SingleAsync(u => u.Email == "lina@bilverkstanvast.example");
        var now = DateTime.UtcNow;

        // Påhittade chassinummer (TESTVIN...) och modellnamn.
        var cases = new List<ClaimCase>
        {
            ClaimCase.Submit(johan.Id, johan.WorkshopId!.Value, "TESTVIN0000000001", "Modell 2",
                new DateOnly(2022, 5, 10), 45_000, "Laddluckan öppnas inte.", 8_500m, ClaimType.Warranty, false, now.AddHours(-26)),
            ClaimCase.Submit(lina.Id, lina.WorkshopId!.Value, "TESTVIN0000000002", "Modell 3",
                new DateOnly(2019, 3, 2), 112_000, "Skärmen startar om under körning.", 14_200m, ClaimType.Goodwill, false, now.AddHours(-50)),
            ClaimCase.Submit(johan.Id, johan.WorkshopId!.Value, "TESTVIN0000000003", "Modell 4",
                new DateOnly(2024, 1, 15), 12_000, "Knackande ljud från framvagnen i låg fart.", 6_300m, ClaimType.Warranty, true, now.AddHours(-3)),
            ClaimCase.Submit(lina.Id, lina.WorkshopId!.Value, "TESTVIN0000000004", "Modell 2",
                new DateOnly(2023, 8, 20), 30_500, "Laddluckan öppnas inte.", 7_900m, ClaimType.Warranty, false, now.AddHours(-5)),
        };

        db.ClaimCases.AddRange(cases);
        await db.SaveChangesAsync();


        // Ärenden som redan är tagna eller beslutade, så att det finns historik och statistik.
        var aisha = await db.Users.SingleAsync(u => u.Email == "aisha@arenden.example");
        var omar = await db.Users.SingleAsync(u => u.Email == "omar@arenden.example");
        var handled = new List<ClaimCase>();

        var c5 = ClaimCase.Submit(johan.Id, johan.WorkshopId!.Value, "TESTVIN0000000005", "Modell 2",
            new DateOnly(2023, 2, 1), 30_000, "Laddluckan öppnas inte.", 8_200m, ClaimType.Warranty, false, now.AddDays(-12));
        c5.Assign(aisha.Id, now.AddDays(-12).AddHours(1));
        c5.Decide(aisha.Id, DecisionOutcome.Approved, null,
            "Felet täcks av garantin. Bilen är under 3 år och har gått 30 000 km.", now.AddDays(-12).AddHours(5));
        handled.Add(c5);

        var c6 = ClaimCase.Submit(lina.Id, lina.WorkshopId!.Value, "TESTVIN0000000006", "Modell 3",
            new DateOnly(2020, 6, 12), 96_000, "Mjukvaran i skärmen hänger sig.", 12_000m, ClaimType.Goodwill, false, now.AddDays(-10));
        c6.Assign(omar.Id, now.AddDays(-9));
        c6.Decide(omar.Id, DecisionOutcome.PartiallyApproved, 6_000m,
            "Bilen ligger nära gränsen för goodwill. Polestar betalar halva kostnaden.", now.AddDays(-6));
        handled.Add(c6);

        var c7 = ClaimCase.Submit(johan.Id, johan.WorkshopId!.Value, "TESTVIN0000000007", "Modell 4",
            new DateOnly(2024, 3, 3), 18_000, "Repa i lacken på dörren.", 4_500m, ClaimType.Warranty, false, now.AddDays(-8));
        c7.Assign(aisha.Id, now.AddDays(-8).AddHours(2));
        c7.Decide(aisha.Id, DecisionOutcome.Rejected,
            null, "Lackskador från yttre påverkan täcks inte av garantin.", now.AddDays(-7));
        handled.Add(c7);

        var c8 = ClaimCase.Submit(lina.Id, lina.WorkshopId!.Value, "TESTVIN0000000008", "Modell 2",
            new DateOnly(2022, 11, 30), 52_000, "Laddluckan öppnas inte.", 7_600m, ClaimType.Warranty, true, now.AddHours(-20));
        c8.Assign(aisha.Id, now.AddHours(-18));
        handled.Add(c8);

        var c9 = ClaimCase.Submit(johan.Id, johan.WorkshopId!.Value, "TESTVIN0000000009", "Modell 3",
            new DateOnly(2021, 9, 14), 71_000, "Varningslampa för batteriet tänds.", 18_900m, ClaimType.Warranty, false, now.AddDays(-2));
        c9.Assign(omar.Id, now.AddDays(-2).AddHours(3));
        c9.RequestInfo(omar.Id, "Skicka felkoden från diagnosen.", now.AddDays(-1));
        handled.Add(c9);

        db.ClaimCases.AddRange(handled);
        await db.SaveChangesAsync();

        foreach (var claim in cases.Concat(handled))
        {
            claim.CaseNumber = $"A-{1000 + claim.Id}";
        }
        await db.SaveChangesAsync();
    }
}
