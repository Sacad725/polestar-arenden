using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-1.4 Komplettera ärende och MB-1 (komplettering)
public class ComplementTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public ComplementTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    private static object Complement(string reply = "Felkod TEST-123.") =>
        new { faultDescription = "Laddluckan öppnas inte. Felkod TEST-123.", estimatedCost = 9000, mileageKm = 45100, reply };

    private async Task<int> CreateWaitingCaseAsync()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        (await aisha.PostAsJsonAsync($"/api/cases/{id}/request-info", new { comment = "Skicka felkoden." })).EnsureSuccessStatusCode();
        return id;
    }

    [Fact]
    public async Task Verkstaden_kompletterar_och_status_blir_under_handlaggning()
    {
        var id = await CreateWaitingCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.PutAsJsonAsync($"/api/cases/{id}/complement", Complement());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("InProgress", json.GetProperty("status").GetString());
        Assert.Equal(9000, json.GetProperty("estimatedCost").GetDecimal());
        Assert.Equal("Aisha Hassan", json.GetProperty("assignedToName").GetString());
    }

    [Fact]
    public async Task Arende_som_inte_vantar_pa_komplettering_ger_409()
    {
        var id = await _factory.CreateCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.PutAsJsonAsync($"/api/cases/{id}/complement", Complement());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Utan_svar_ger_400()
    {
        var id = await CreateWaitingCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.PutAsJsonAsync($"/api/cases/{id}/complement", Complement(reply: ""));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // MB-1
    [Fact]
    public async Task Annan_verkstad_som_kompletterar_far_404_och_inget_andras()
    {
        var id = await CreateWaitingCaseAsync();
        var lina = await _factory.LoginAsync(TestHelpers.Lina);

        var response = await lina.PutAsJsonAsync($"/api/cases/{id}/complement", Complement());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var johan = await _factory.LoginAsync(TestHelpers.Johan);
        var detail = await johan.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal("WaitingForWorkshop", detail.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Handlaggare_far_403()
    {
        var id = await CreateWaitingCaseAsync();
        var aisha = await _factory.LoginAsync(TestHelpers.Aisha);

        var response = await aisha.PutAsJsonAsync($"/api/cases/{id}/complement", Complement());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
