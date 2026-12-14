using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-3.1 Se beslutstid och MB-3
public class StatsTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public StatsTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Teamledaren_ser_genomsnitt_median_och_andel_inom_tva_dagar()
    {
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);

        var response = await charlie.GetAsync("/api/stats/decision-time");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        // Testdatan har beslutade ärenden.
        Assert.True(json.GetProperty("decidedCount").GetInt32() > 0);
        Assert.True(json.GetProperty("averageDays").GetDouble() > 0);
        Assert.True(json.GetProperty("medianDays").GetDouble() > 0);
        var share = json.GetProperty("shareWithinGoal").GetDouble();
        Assert.InRange(share, 0, 1);
        Assert.Equal(2.0, json.GetProperty("goalDays").GetDouble());
    }

    // MB-3
    [Theory]
    [InlineData(TestHelpers.Johan)]
    [InlineData(TestHelpers.Aisha)]
    public async Task Verkstad_och_handlaggare_far_403_pa_statistik(string email)
    {
        var client = await _factory.LoginAsync(email);

        var response = await client.GetAsync("/api/stats/decision-time");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Inte_inloggad_far_401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/stats/decision-time");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

// US-3.5 Beslutstid per handläggare och MB-5
public class PerHandlerStatsTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public PerHandlerStatsTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Teamledaren_ser_beslutstid_per_handlaggare()
    {
        var charlie = await _factory.LoginAsync(TestHelpers.Charlie);

        var response = await charlie.GetAsync("/api/stats/per-handler");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var list = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        Assert.Contains(list!, h => h.GetProperty("handlerName").GetString() == "Aisha Hassan");
    }

    // MB-5 (och MB-3 för verkstad)
    [Theory]
    [InlineData(TestHelpers.Aisha)]
    [InlineData(TestHelpers.Omar)]
    [InlineData(TestHelpers.Johan)]
    public async Task Handlaggare_och_verkstad_far_403(string email)
    {
        var client = await _factory.LoginAsync(email);

        var response = await client.GetAsync("/api/stats/per-handler");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
