using PolestarArenden.Infrastructure.Data;

namespace PolestarArenden.UnitTests;

// #44 Driftsättning: Renders databasadress görs om till Npgsql-format.
public class DatabaseUrlTests
{
    [Fact]
    public void Postgres_adress_blir_npgsql_anslutning()
    {
        var result = DatabaseUrl.ToNpgsql("postgres://anvandare:hemligt%21@db.example:5432/polestar");

        Assert.Equal("Host=db.example;Port=5432;Database=polestar;Username=anvandare;Password=hemligt!;SSL Mode=Prefer", result);
    }

    [Fact]
    public void Utan_port_anvands_5432()
    {
        var result = DatabaseUrl.ToNpgsql("postgresql://u:p@db.example/polestar");

        Assert.Contains("Port=5432", result);
    }
}
