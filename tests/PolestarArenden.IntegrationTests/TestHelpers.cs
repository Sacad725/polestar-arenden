using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

public static class TestHelpers
{
    public const string Password = "Test1234!";
    public const string Johan = "johan@molndal.example";
    public const string Lina = "lina@bilverkstanvast.example";
    public const string Aisha = "aisha@arenden.example";
    public const string Omar = "omar@arenden.example";
    public const string Charlie = "charlie@arenden.example";

    // Loggar in och returnerar en klient som skickar token i varje anrop.
    public static async Task<HttpClient> LoginAsync(this TestApiFactory factory, string email)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", json.GetProperty("token").GetString());
        return client;
    }
}
