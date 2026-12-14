using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-2.2 Ta ett ärende
public class AssignCaseTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public AssignCaseTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    // Johan skapar ett nytt ärende som testet kan ta.
    private async Task<int> CreateCaseAsync()
    {
        var johan = await _factory.LoginAsync(TestHelpers.Johan);
        var response = await johan.PostAsJsonAsync("/api/cases", CaseTestData.ValidCase());
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
    }

    [Fact]
    public async Task Handlaggare_tar_arende_och_blir_ansvarig()
    {
        var id = await CreateCaseAsync();
        var aisha = await _factory.LoginAsync(TestHelpers.Aisha);

        var response = await aisha.PostAsync($"/api/cases/{id}/assign", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("InProgress", json.GetProperty("status").GetString());
        Assert.Equal("Aisha Hassan", json.GetProperty("assignedToName").GetString());

        var mine = await aisha.GetFromJsonAsync<List<JsonElement>>("/api/cases?mine=true");
        Assert.Contains(mine!, c => c.GetProperty("id").GetInt32() == id);
    }

    [Fact]
    public async Task Kollega_har_redan_tagit_arendet_ger_409()
    {
        var id = await CreateCaseAsync();
        var aisha = await _factory.LoginAsync(TestHelpers.Aisha);
        var omar = await _factory.LoginAsync(TestHelpers.Omar);
        await aisha.PostAsync($"/api/cases/{id}/assign", null);

        var response = await omar.PostAsync($"/api/cases/{id}/assign", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Ärendet är redan taget", json.GetProperty("title").GetString());
    }

    [Theory]
    [InlineData(TestHelpers.Johan)]
    [InlineData(TestHelpers.Charlie)]
    public async Task Verkstad_och_teamledare_far_403(string email)
    {
        var id = await CreateCaseAsync();
        var client = await _factory.LoginAsync(email);

        var response = await client.PostAsync($"/api/cases/{id}/assign", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Arende_som_inte_finns_ger_404()
    {
        var aisha = await _factory.LoginAsync(TestHelpers.Aisha);

        var response = await aisha.PostAsync("/api/cases/999999/assign", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
