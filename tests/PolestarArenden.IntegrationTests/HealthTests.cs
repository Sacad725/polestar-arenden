using System.Net;

namespace PolestarArenden.IntegrationTests;

public class HealthTests : IClassFixture<TestApiFactory>
{
    private readonly HttpClient _client;

    public HealthTests(TestApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_svarar_200()
    {
        var response = await _client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
