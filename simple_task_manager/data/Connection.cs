using Npgsql;

namespace Data.Connection;
class Connection
{
    private static string GetConnectionString()
    {
        var user = Environment.GetEnvironmentVariable("POSTGRES_USER");
        var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");
        var db = Environment.GetEnvironmentVariable("POSTGRES_DB");
        Console.WriteLine($"User: {user}\nPassword: {password}\nDB: {db}");
        return $"Server=127.0.0.1;Port=5432;Database={db};User Id={user};Password={password};";
    }

    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(GetConnectionString());
    }

}