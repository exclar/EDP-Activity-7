using MySqlConnector;

namespace InformationSystem.Data;

/// <summary>
/// Central MySQL connectivity for the Information System (public class as required).
/// </summary>
public class DatabaseConnection
{
    public const string ConnectionName = "EcommerceDb";

    public static string GetConnectionString()
    {
        var cs = System.Configuration.ConfigurationManager.ConnectionStrings[ConnectionName]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(cs))
            throw new InvalidOperationException($"Add connection string '{ConnectionName}' to App.config.");
        return cs;
    }

    public static MySqlConnection CreateConnection()
    {
        return new MySqlConnection(GetConnectionString());
    }
}
