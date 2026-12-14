using PolestarArenden.Application.Auth;
using PolestarArenden.Domain.Entities;

namespace PolestarArenden.UnitTests;

// US-4.1 Logga in med roll
public class AuthServiceTests
{
    private readonly User _johan = new()
    {
        Id = 1, Email = "johan@molndal.example", Name = "Johan Berg", Role = Role.Workshop,
        PasswordHash = "hemligt", WorkshopId = 1,
    };

    private AuthService CreateService() =>
        new(new FakeUsers(_johan), new FakePasswords(), new FakeTokens());

    [Fact]
    public async Task Ratt_epost_och_losenord_ger_token_och_roll()
    {
        var result = await CreateService().LoginAsync(new LoginRequest { Email = "johan@molndal.example", Password = "hemligt" });

        Assert.NotNull(result);
        Assert.Equal("token-1", result.Token);
        Assert.Equal("Workshop", result.User.Role);
    }

    [Fact]
    public async Task Fel_losenord_ger_null()
    {
        var result = await CreateService().LoginAsync(new LoginRequest { Email = "johan@molndal.example", Password = "fel" });

        Assert.Null(result);
    }

    [Fact]
    public async Task Okand_epost_ger_null()
    {
        var result = await CreateService().LoginAsync(new LoginRequest { Email = "finns.inte@example.com", Password = "hemligt" });

        Assert.Null(result);
    }

    [Fact]
    public async Task Epost_med_stora_bokstaver_och_mellanslag_fungerar()
    {
        var result = await CreateService().LoginAsync(new LoginRequest { Email = "  JOHAN@Molndal.example ", Password = "hemligt" });

        Assert.NotNull(result);
    }

    private class FakeUsers(User user) : IUserRepository
    {
        public Task<User?> GetByEmailAsync(string email) => Task.FromResult(email == user.Email ? user : null);
        public Task<User?> GetByIdAsync(int id) => Task.FromResult(id == user.Id ? user : null);
    }

    private class FakePasswords : IPasswordService
    {
        public string Hash(User user, string password) => password;
        public bool Verify(User user, string password) => user.PasswordHash == password;
    }

    private class FakeTokens : ITokenService
    {
        public string CreateToken(User user) => $"token-{user.Id}";
    }
}
