using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-1.5 Se beslut och motivering
public class SeeDecisionTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public SeeDecisionTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Verkstaden_ser_beslut_belopp_motivering_och_datum()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        await aisha.PostAsJsonAsync($"/api/cases/{id}/decision",
            new { outcome = "PartiallyApproved", approvedAmount = 4000, motivation = "Polestar betalar halva kostnaden." });
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.GetAsync($"/api/cases/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var decision = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("decision");
        Assert.Equal("PartiallyApproved", decision.GetProperty("outcome").GetString());
        Assert.Equal(4000, decision.GetProperty("approvedAmount").GetDecimal());
        Assert.Equal("Polestar betalar halva kostnaden.", decision.GetProperty("motivation").GetString());
        Assert.Equal("Aisha Hassan", decision.GetProperty("decidedByName").GetString());
        Assert.True(decision.GetProperty("decidedAt").GetDateTime() > DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public async Task Listan_visar_beslutet()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", new { outcome = "Approved", motivation = "Täcks av garantin." });
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var list = await johan.GetFromJsonAsync<List<JsonElement>>("/api/cases");

        var row = list!.Single(c => c.GetProperty("id").GetInt32() == id);
        Assert.Equal("Approved", row.GetProperty("decisionOutcome").GetString());
    }

    [Fact]
    public async Task Ej_beslutat_arende_har_inget_beslut()
    {
        var id = await _factory.CreateCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var json = await johan.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");

        Assert.Equal(JsonValueKind.Null, json.GetProperty("decision").ValueKind);
    }
}
