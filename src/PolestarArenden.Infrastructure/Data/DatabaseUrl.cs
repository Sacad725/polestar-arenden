namespace PolestarArenden.Infrastructure.Data;

// Render ger databasen som en adress: postgres://användare:lösenord@värd:port/databas
// Npgsql vill ha formatet "Host=...;Username=...". Här gör vi om den.
public static class DatabaseUrl
{
    public static string ToNpgsql(string url)
    {
        var uri = new Uri(url);
        var userInfo = uri.UserInfo.Split(':', 2);
        var port = uri.Port > 0 ? uri.Port : 5432;
        return $"Host={uri.Host};Port={port};Database={uri.AbsolutePath.TrimStart('/')};" +
               $"Username={Uri.UnescapeDataString(userInfo[0])};Password={Uri.UnescapeDataString(userInfo.ElementAtOrDefault(1) ?? "")};" +
               "SSL Mode=Prefer";
    }
}
