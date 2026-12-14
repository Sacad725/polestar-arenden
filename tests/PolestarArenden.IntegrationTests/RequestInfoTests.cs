using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace PolestarArenden.IntegrationTests;

// US-2.4 Begära komplettering
public class RequestInfoTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public RequestInfoTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Ansvarig_handlaggare_begar_komplettering()
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/request-info", new { comment = "Skicka felkoden." });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("WaitingForWorkshop", json.GetProperty("status").GetString());
        Assert.Equal("Skicka felkoden.", json.GetProperty("infoRequest").GetString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Utan_text_ger_400(string comment)
    {
        var (id, aisha) = await _factory.CreateAssignedCaseAsync();

        var response = await aisha.PostAsJsonAsync($"/api/cases/{id}/request-info", new { comment });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Verkstad_far_403()
    {
        var (id, _) = await _factory.CreateAssignedCaseAsync();
        var johan = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await johan.PostAsJsonAsync($"/api/cases/{id}/request-info", new { comment = "Hej" });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
