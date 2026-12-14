using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PolestarArenden.Domain.Entities;
using PolestarArenden.Infrastructure.Data;

namespace PolestarArenden.IntegrationTests;

// US-1.2 Se mina ärenden och MB-1 (listan)
public class ListCasesTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public ListCasesTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    private static async Task<List<JsonElement>> GetListAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/cases");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>())!;
    }

    [Theory]
    [InlineData(TestHelpers.Johan, "Mölndal Bilservice")]
    [InlineData(TestHelpers.Lina, "Bilverkstan Väst")]
    public async Task Verkstad_ser_bara_sin_egen_verkstads_arenden(string email, string workshop)
    {
        var list = await GetListAsync(await _factory.LoginAsync(email));

        Assert.NotEmpty(list);
        Assert.All(list, c => Assert.Equal(workshop, c.GetProperty("workshopName").GetString()));
    }

    [Fact]
    public async Task Listan_visar_status_och_datum()
    {
        var list = await GetListAsync(await _factory.LoginAsync(TestHelpers.Johan));

        Assert.All(list, c =>
        {
            Assert.False(string.IsNullOrEmpty(c.GetProperty("status").GetString()));
            Assert.True(c.GetProperty("submittedAt").GetDateTime() > DateTime.MinValue);
        });
    }

    [Fact]
    public async Task Arende_som_vantar_pa_komplettering_har_den_statusen_i_listan()
    {
        int id;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var claim = db.ClaimCases.First(c => c.Workshop!.Name == "Mölndal Bilservice");
            claim.Status = CaseStatus.WaitingForWorkshop;
            await db.SaveChangesAsync();
            id = claim.Id;
        }

        var list = await GetListAsync(await _factory.LoginAsync(TestHelpers.Johan));

        var row = list.Single(c => c.GetProperty("id").GetInt32() == id);
        Assert.Equal("WaitingForWorkshop", row.GetProperty("status").GetString());
    }

    [Theory]
    [InlineData(TestHelpers.Aisha)]
    [InlineData(TestHelpers.Charlie)]
    public async Task Handlaggare_och_teamledare_ser_alla_verkstader(string email)
    {
        var list = await GetListAsync(await _factory.LoginAsync(email));

        var workshops = list.Select(c => c.GetProperty("workshopName").GetString()).Distinct().ToList();
        Assert.Contains("Mölndal Bilservice", workshops);
        Assert.Contains("Bilverkstan Väst", workshops);
    }

    [Fact]
    public async Task Inte_inloggad_far_401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/cases");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
