using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-2.3 Besluta med motivering, MB-2 och MB-4
public class DecideCaseTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public DecideCaseTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    private static object Decision(string outcome, decimal? amount, string? motivation) =>
        new { outcome, approvedAmount = amount, motivation };

    [Theory]
    [InlineData("Approved", null)]
    [InlineData("PartiallyApproved", 4000)]
    [InlineData("Rejected", null)]
    public async Task Ansvarig_handlaggare_beslutar_och_status_blir_beslutat(string outcome, int? amount)
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", Decision(outcome, amount, "Motivering."));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Decided", json.GetProperty("status").GetString());
        Assert.Equal(outcome, json.GetProperty("decision").GetProperty("outcome").GetString());
        Assert.Equal("Aisha Hassan", json.GetProperty("decision").GetProperty("decidedByName").GetString());
    }

    // MB-4
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Tom_motivering_ger_400(string motivation)
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", Decision("Approved", null, motivation));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // MB-4
    [Theory]
    [InlineData(9000)]
    [InlineData(-1)]
    public async Task Delvis_godkant_med_for_stort_eller_negativt_belopp_ger_400(int amount)
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", Decision("PartiallyApproved", amount, "Motivering."));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var detail = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal(JsonValueKind.Null, detail.GetProperty("decision").ValueKind);
    }

    [Fact]
    public async Task Besluta_igen_ger_409()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", Decision("Approved", null, "Ok."));

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/decision", Decision("Rejected", null, "Nej."));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // MB-2
    [Fact]
    public async Task Verkstad_som_beslutar_far_403_och_inget_beslut_sparas()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.PostAsJsonAsync($"/api/cases/{id}/decision", Decision("Approved", null, "Godkänn mitt ärende."));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        var detail = await aisha.GetFromJsonAsync<JsonElement>($"/api/cases/{id}");
        Assert.Equal(JsonValueKind.Null, detail.GetProperty("decision").ValueKind);
        Assert.Equal("InProgress", detail.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Handlaggare_som_inte_ar_ansvarig_far_403()
    {
        var (id, _) = await _factory.CreateAssignedCaseAsync();
        var omar = await _factory.LoginAsync(TestHelpers.Omar);

        var response = await omar.PostAsJsonAsync($"/api/cases/{id}/decision", Decision("Approved", null, "Ok."));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}

// MB-1: en verkstad läser en annan verkstads ärende
public class CaseAccessTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public CaseAccessTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Verkstad_ser_sitt_eget_arende()
    {
        var id = await _factory.CreateCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.GetAsync($"/api/cases/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Annan_verkstads_arende_ger_404()
    {
        var id = await _factory.CreateCaseAsync();
        var lina = await _factory.LoginAsync(TestHelpers.Lina);

        var response = await lina.GetAsync($"/api/cases/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
