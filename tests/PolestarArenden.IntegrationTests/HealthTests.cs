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

// #44: React-sidor visas från samma app, men okända /api-adresser ger 404.
public class UnknownApiTests : IClassFixture<TestApiFactory>
{
    private readonly TestApiFactory _factory;

    public UnknownApiTests(TestApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Okand_api_adress_ger_404()
    {
        var client = await _factory.LoginAsync(TestHelpers.Charlie);

        var response = await client.GetAsync("/api/finns-inte");

        Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
    }
}
