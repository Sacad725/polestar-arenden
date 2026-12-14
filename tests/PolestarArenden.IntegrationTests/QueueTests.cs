using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using PolestarArenden.Infrastructure.Data;

namespace PolestarArenden.IntegrationTests;

// US-2.1 Se kön i rätt ordning
public class QueueTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public QueueTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    private async Task<List<JsonElement>> GetQueueAsync()
    {
        var client = await _factory.LoginAsync(TestHelpers.Aisha);
        var response = await client.GetAsync("/api/queue");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<List<JsonElement>>())!;
    }

    [Fact]
    public async Task Bilen_star_kvar_forst_sedan_aldst_forst()
    {
        var queue = await GetQueueAsync();

        Assert.NotEmpty(queue);
        var stays = queue.Select(c => c.GetProperty("carStaysAtWorkshop").GetBoolean()).ToList();
        // Alla "står kvar" ska komma före alla andra.
        Assert.Equal(stays.OrderByDescending(s => s), stays);

        var others = queue.Where(c => !c.GetProperty("carStaysAtWorkshop").GetBoolean())
            .Select(c => c.GetProperty("submittedAt").GetDateTime()).ToList();
        Assert.Equal(others.Order(), others);
    }

    [Fact]
    public async Task Ett_taget_arende_visas_inte_i_kon()
    {
        int id;
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var omar = db.Users.Single(u => u.Email == TestHelpers.Omar);
            var claim = db.ClaimCases.First(c => c.AssignedToId == null);
            claim.AssignedToId = omar.Id;
            claim.Status = Domain.Entities.CaseStatus.InProgress;
            await db.SaveChangesAsync();
            id = claim.Id;
        }

        var queue = await GetQueueAsync();

        Assert.DoesNotContain(queue, c => c.GetProperty("id").GetInt32() == id);
    }

    [Theory]
    [InlineData(TestHelpers.Johan)]
    [InlineData(TestHelpers.Charlie)]
    public async Task Verkstad_och_teamledare_far_403(string email)
    {
        var client = await _factory.LoginAsync(email);

        var response = await client.GetAsync("/api/queue");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
