using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-3.2 Historik, MB-1 (historik) och MB-6
public class HistoryTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public HistoryTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    // Hela flödet: skapa, ta, begär komplettering, komplettera, besluta.
    private async Task<int> RunFullFlowAsync()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);
        (await aisha.PostAsJsonAsync($"/api/cases/{id}/request-info", new { comment = "Skicka felkoden." })).EnsureSuccessStatusCode();
        (await johan.PutAsJsonAsync($"/api/cases/{id}/complement",
            new { faultDescription = "Fel", estimatedCost = 8500, mileageKm = 45000, reply = "Felkod TEST-123." })).EnsureSuccessStatusCode();
        (await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", new { outcome = "Approved", motivation = "Ok." })).EnsureSuccessStatusCode();
        return id;
    }

    private static async Task<List<JsonElement>> GetEventsAsync(HttpClient client, int id)
    {
        var response = await client.GetAsync($"/api/cases/{id}/events");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>())!;
    }

    [Theory]
    [InlineData(TestHelpers.Johan)]
    [InlineData(TestHelpers.Aisha)]
    [InlineData(TestHelpers.Charlie)]
    public async Task Varje_steg_sparas_med_anvandare_tid_och_ny_status(string viewer)
    {
        var id = await RunFullFlowAsync();

        var events = await GetEventsAsync(await _factory.LoginAsync(viewer), id);

        Assert.Equal(["Created", "Assigned", "InfoRequested", "Complemented", "Decided"],
            events.Select(e => e.GetProperty("eventType").GetString()));
        Assert.Equal(["Johan Berg", "Aisha Hassan", "Aisha Hassan", "Johan Berg", "Aisha Hassan"],
            events.Select(e => e.GetProperty("userName").GetString()));
        Assert.Equal("Decided", events[^1].GetProperty("toStatus").GetString());
        Assert.All(events, e => Assert.True(e.GetProperty("createdAt").GetDateTime() > DateTime.MinValue));
    }

    // MB-1
    [Fact]
    public async Task Annan_verkstads_historik_ger_404()
    {
        var id = await _factory.CreateCaseAsync();
        var lina = await _factory.LoginAsync(TestHelpers.Lina);

        var response = await lina.GetAsync($"/api/cases/{id}/events");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // MB-6
    [Theory]
    [InlineData(TestHelpers.Johan)]
    [InlineData(TestHelpers.Aisha)]
    [InlineData(TestHelpers.Charlie)]
    public async Task Det_gar_inte_att_andra_eller_ta_bort_historik_eller_beslut(string email)
    {
        var id = await RunFullFlowAsync();
        var client = await _factory.LoginAsync(email);
        var before = await GetEventsAsync(await _factory.LoginAsync(TestHelpers.Charlie), id);

        var attempts = new[]
        {
            await client.PutAsJsonAsync($"/api/cases/{id}/events/1", new { comment = "Ändrad" }),
            await client.DeleteAsync($"/api/cases/{id}/events/1"),
            await client.PutAsJsonAsync($"/api/cases/{id}/events", new { comment = "Ändrad" }),
            await client.DeleteAsync($"/api/cases/{id}/events"),
            await client.PutAsJsonAsync($"/api/cases/{id}/decision", new { outcome = "Rejected", motivation = "Ändrad" }),
            await client.DeleteAsync($"/api/cases/{id}/decision"),
        };

        Assert.All(attempts, r => Assert.Contains(r.StatusCode, new[] { HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed }));
        var after = await GetEventsAsync(await _factory.LoginAsync(TestHelpers.Charlie), id);
        Assert.Equal(before.Select(e => e.ToString()), after.Select(e => e.ToString()));
        var detail = await client.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal("Approved", detail.GetProperty("decision").GetProperty("outcome").GetString());
    }
}
