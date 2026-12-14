using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-4.1 Logga in med roll
public class AuthTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public AuthTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData(TestHelpers.Johan, "Workshop")]
    [InlineData(TestHelpers.Aisha, "Handler")]
    [InlineData(TestHelpers.Charlie, "TeamLead")]
    public async Task Ratt_losenord_ger_200_token_och_roll(string email, string role)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = TestHelpers.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.False(string.IsNullOrEmpty(json.GetProperty("token").GetString()));
        Assert.Equal(role, json.GetProperty("user").GetProperty("role").GetString());
    }

    [Fact]
    public async Task Fel_losenord_ger_401_och_meddelande()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = TestHelpers.Johan, password = "fel" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Fel e-post eller lösenord", json.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Tom_epost_ger_400()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "", password = "x" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Skyddat_api_utan_token_ger_401()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Skyddat_api_med_falsk_token_ger_401()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "inte.en.riktig.token");

        var response = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_visar_inloggad_anvandare_utan_losenordshash()
    {
        var client = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await client.GetAsync("/api/auth/me");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Mölndal Bilservice", body);
        Assert.DoesNotContain("passwordHash", body, StringComparison.OrdinalIgnoreCase);
    }
}
