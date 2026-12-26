using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-3.6 Godkänna stort belopp (över 20 000 kr)
public class TeamLeadApprovalTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public TeamLeadApprovalTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    // Aisha beslutar Godkänt på ett ärende som kostar 25 000 kr.
    private async Task<(int Id, HttpClient Aisha)> LargeDecisionAsync()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync(cost: 25_000);
        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/decision",
            new { outcome = "Approved", motivation = "Täcks av garantin." });
        response.EnsureSuccessStatusCode();
        return (id, aisha);
    }

    [Fact]
    public async Task Beslut_over_20000_kr_far_status_vantar_pa_teamledare()
    {
        var (id, aisha) = await LargeDecisionAsync();

        var detail = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");

        Assert.Equal("WaitingForTeamLead", detail.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Teamledaren_godkanner_och_status_blir_beslutat_med_namnet()
    {
        var (id, _) = await LargeDecisionAsync();
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);

        var response = await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval", new { approve = true });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Decided", json.GetProperty("status").GetString());
        Assert.Equal("Charlie Lind", json.GetProperty("decision").GetProperty("approvedByTeamLeadName").GetString());
    }

    [Fact]
    public async Task Handlaggare_som_forsoker_godkanna_far_403()
    {
        var (id, aisha) = await LargeDecisionAsync();

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval", new { approve = true });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var detail = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal("WaitingForTeamLead", detail.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Verkstad_som_forsoker_godkanna_far_403()
    {
        var (id, _) = await LargeDecisionAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval", new { approve = true });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Verkstaden_ser_inte_beslutet_forran_teamledaren_har_godkant()
    {
        var (id, _) = await LargeDecisionAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var before = await johan.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal(JsonValueKind.Null, before.GetProperty("decision").ValueKind);

        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);
        (await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval", new { approve = true })).EnsureSuccessStatusCode();

        var after = await johan.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal("Approved", after.GetProperty("decision").GetProperty("outcome").GetString());
    }

    [Fact]
    public async Task Skicka_tillbaka_ger_arendet_till_handlaggaren_igen()
    {
        var (id, aisha) = await LargeDecisionAsync();
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);

        var response = await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval",
            new { approve = false, comment = "Kontrollera kostnaden." });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var detail = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal("InProgress", detail.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, detail.GetProperty("decision").ValueKind);

        var again = await aisha.PostAsJsonAsync($"/api/cases/{id}/decision",
            new { outcome = "PartiallyApproved", approvedAmount = 15000, motivation = "Halva kostnaden." });
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
    }

    // Komplettering Del B, punkt 4: det första beslutet finns kvar i historiken efter att teamledaren skickat tillbaka.
    [Fact]
    public async Task Forsta_beslutet_syns_i_historiken_efter_skicka_tillbaka()
    {
        var (id, aisha) = await LargeDecisionAsync();
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);
        (await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval",
            new { approve = false, comment = "Kontrollera kostnaden." })).EnsureSuccessStatusCode();

        var events = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}/events");

        var first = events.EnumerateArray().Single(e => e.GetProperty("eventType").GetString() == "Decided");
        Assert.Equal("Godkänt, 25 000 kr. Motivering: Täcks av garantin.", first.GetProperty("comment").GetString());
        Assert.Equal("TeamLeadReturned", events.EnumerateArray().Last().GetProperty("eventType").GetString());
    }

    // Komplettering Del B, punkt 5: verkstaden ser inte teamledarens kommentar till handläggaren.
    [Fact]
    public async Task Verkstaden_ser_inte_teamledarens_kommentar_i_historiken()
    {
        var (id, aisha) = await LargeDecisionAsync();
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);
        (await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval",
            new { approve = false, comment = "Kontrollera kostnaden." })).EnsureSuccessStatusCode();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var forWorkshop = await johan.GetFromJsonAsync<JsonElement>($"/api/cases/{id}/events");
        var forHandler = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}/events");

        var returned = forWorkshop.EnumerateArray().Single(e => e.GetProperty("eventType").GetString() == "TeamLeadReturned");
        Assert.Equal(JsonValueKind.Null, returned.GetProperty("comment").ValueKind);
        Assert.DoesNotContain("Kontrollera kostnaden.", forWorkshop.GetRawText());
        Assert.DoesNotContain("Täcks av garantin.", forWorkshop.GetRawText());
        Assert.Contains("Kontrollera kostnaden.", forHandler.GetRawText());
    }

    [Fact]
    public async Task Godkanna_arende_som_inte_vantar_ger_409()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        (await aisha.PostAsJsonAsync($"/api/cases/{id}/decision",
            new { outcome = "Approved", motivation = "Ok." })).EnsureSuccessStatusCode();
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);

        var response = await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval", new { approve = true });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Historiken_visar_vem_som_godkande()
    {
        var (id, aisha) = await LargeDecisionAsync();
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);
        (await charlie.PostAsJsonAsync($"/api/cases/{id}/teamlead-approval", new { approve = true })).EnsureSuccessStatusCode();

        var events = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}/events");

        var last = events.EnumerateArray().Last();
        Assert.Equal("TeamLeadApproved", last.GetProperty("eventType").GetString());
        Assert.Equal("Charlie Lind", last.GetProperty("userName").GetString());
    }
}
