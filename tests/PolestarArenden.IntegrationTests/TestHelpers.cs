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

public static class CaseTestData
{
    // Ett giltigt ärende. Ändra det som testet behöver.
    public static Dictionary<string, object?> ValidCase() => new()
    {
        ["vin"] = "TESTVIN0000000099",
        ["carModel"] = "Modell 2",
        ["firstRegistrationDate"] = "2022-05-10",
        ["mileageKm"] = 45000,
        ["faultDescription"] = "Laddluckan öppnas inte.",
        ["estimatedCost"] = 8500,
        ["proposedType"] = "Warranty",
    };
}

public static class CaseFlow
{
    // Johan skapar ett ärende. Returnerar id.
    public static async Task<int> CreateCaseAsync(this TestApiFactory factory, decimal cost = 8500)
    {
        var johan = await factory.LoginAsync(TestHelpers.Johan);
        var body = CaseTestData.ValidCase();
        body["estimatedCost"] = cost;
        var response = await johan.PostAsJsonAsync("/api/cases", body);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }

    // Johan skapar ett ärende och Aisha tar det. Returnerar id och Aishas klient.
    public static async Task<(int Id, HttpClient Aisha)> CreateAssignedCaseAsync(this TestApiFactory factory, decimal cost = 8500)
    {
        var id = await factory.CreateCaseAsync(cost);
        var aisha = await factory.LoginAsync(TestHelpers.Aisha);
        (await aisha.PostAsync($"/api/cases/{id}/assign", null)).EnsureSuccessStatusCode();
        return (id, aisha);
    }
}
