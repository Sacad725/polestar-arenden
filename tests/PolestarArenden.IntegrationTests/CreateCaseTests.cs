using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PolestarArenden.Domain.Entities;
using PolestarArenden.Infrastructure.Data;

namespace PolestarArenden.IntegrationTests;

// US-1.1 Skapa ärende
public class CreateCaseTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public CreateCaseTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Verkstad_skapar_arende_som_far_status_inskickat_och_min_verkstad()
    {
        var client = await _factory.LoginAsync(TestHelpers.Johan);

        var response = await client.PostAsJsonAsync("/api/cases", CaseTestData.ValidCase());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Submitted", json.GetProperty("status").GetString());
        Assert.Equal("Mölndal Bilservice", json.GetProperty("workshopName").GetString());
        Assert.StartsWith("A-", json.GetProperty("caseNumber").GetString());
    }

    [Fact]
    public async Task Handelsen_skapat_sparas_med_mitt_namn_och_tid()
    {
        var client = await _factory.LoginAsync(TestHelpers.Johan);
        var response = await client.PostAsJsonAsync("/api/cases", CaseTestData.ValidCase());
        var id = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var ev = await db.CaseEvents.Include(e => e.User).SingleAsync(e => e.CaseId == id);

        Assert.Equal(EventType.Created, ev.EventType);
        Assert.Equal("Johan Berg", ev.User!.Name);
        Assert.True(ev.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
    }

    [Theory]
    [InlineData("vin")]
    [InlineData("carModel")]
    [InlineData("firstRegistrationDate")]
    [InlineData("mileageKm")]
    [InlineData("faultDescription")]
    [InlineData("estimatedCost")]
    [InlineData("proposedType")]
    public async Task Saknat_obligatoriskt_falt_ger_400_med_fel_vid_faltet(string field)
    {
        var client = await _factory.LoginAsync(TestHelpers.Johan);
        var body = CaseTestData.ValidCase();
        body.Remove(field);

        var response = await client.PostAsJsonAsync("/api/cases", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var errorFields = json.GetProperty("errors").EnumerateObject().Select(p => p.Name.ToLowerInvariant());
        Assert.Contains(field.ToLowerInvariant(), errorFields);
    }

    [Theory]
    [InlineData("estimatedCost")]
    [InlineData("mileageKm")]
    public async Task Negativ_kostnad_eller_matarstallning_ger_400(string field)
    {
        var client = await _factory.LoginAsync(TestHelpers.Johan);
        var body = CaseTestData.ValidCase();
        body[field] = -1;

        var response = await client.PostAsJsonAsync("/api/cases", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(TestHelpers.Aisha)]
    [InlineData(TestHelpers.Charlie)]
    public async Task Handlaggare_och_teamledare_far_403_nar_de_skapar(string email)
    {
        var client = await _factory.LoginAsync(email);

        var response = await client.PostAsJsonAsync("/api/cases", CaseTestData.ValidCase());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Inte_inloggad_far_401()
    {
        var response = await _factory.CreateClient().PostAsJsonAsync("/api/cases", CaseTestData.ValidCase());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}

// US-1.3 Markera att bilen står kvar
public class CarStaysAtWorkshopTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public CarStaysAtWorkshopTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Markeringen_sparas_pa_arendet(bool staysAtWorkshop)
    {
        var client = await _factory.LoginAsync(TestHelpers.Johan);
        var body = CaseTestData.ValidCase();
        body["carStaysAtWorkshop"] = staysAtWorkshop;

        var response = await client.PostAsJsonAsync("/api/cases", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(staysAtWorkshop, json.GetProperty("carStaysAtWorkshop").GetBoolean());
    }
}
