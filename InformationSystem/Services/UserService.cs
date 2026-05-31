using BCrypt.Net;
using InformationSystem.Data;
using InformationSystem.Models;
using MySqlConnector;

namespace InformationSystem.Services;

internal sealed class UserService
{
    public AppUser? Authenticate(string username, string password)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT user_id, username, email, full_name, role, is_active, password_hash, created_at
            FROM app_users
            WHERE username = @u
            LIMIT 1
            """;
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username);
        using var r = cmd.ExecuteReader();
        if (!r.Read())
            return null;

        var isActive = r.GetInt32("is_active") != 0;
        if (!isActive)
            return null;

        var hash = r.GetString("password_hash");
        if (!BCrypt.Net.BCrypt.Verify(password, hash))
            return null;

        return MapReader(r);
    }

    public bool ResetPasswordIfUsernameAndEmailMatch(string username, string email, string newPassword)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        const string find = """
            SELECT user_id FROM app_users
            WHERE username = @u AND email = @e AND is_active = 1
            LIMIT 1
            """;
        int userId;
        using (var cmd = new MySqlCommand(find, conn))
        {
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@e", email);
            var o = cmd.ExecuteScalar();
            if (o is null || o is DBNull)
                return false;
            userId = Convert.ToInt32(o);
        }

        var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        const string upd = "UPDATE app_users SET password_hash = @h WHERE user_id = @id";
        using (var cmd = new MySqlCommand(upd, conn))
        {
            cmd.Parameters.AddWithValue("@h", newHash);
            cmd.Parameters.AddWithValue("@id", userId);
            return cmd.ExecuteNonQuery() == 1;
        }
    }

    public List<AppUser> SearchUsers(string? term)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        var t = string.IsNullOrWhiteSpace(term) ? null : term.Trim();
        var sql = t is null
            ? """
              SELECT user_id, username, email, full_name, role, is_active, created_at
              FROM app_users
              ORDER BY username
              """
            : """
              SELECT user_id, username, email, full_name, role, is_active, created_at
              FROM app_users
              WHERE username LIKE @like OR email LIKE @like OR full_name LIKE @like
              ORDER BY username
              """;
        using var cmd = new MySqlCommand(sql, conn);
        if (t is not null)
            cmd.Parameters.AddWithValue("@like", "%" + t + "%");

        var list = new List<AppUser>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(MapReaderPublic(r));
        return list;
    }

    public void AddUser(string username, string email, string fullName, string password, string role)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        const string sql = """
            INSERT INTO app_users (username, email, password_hash, full_name, role, is_active)
            VALUES (@u, @e, @p, @f, @r, 1)
            """;
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", username.Trim());
        cmd.Parameters.AddWithValue("@e", email.Trim());
        cmd.Parameters.AddWithValue("@p", BCrypt.Net.BCrypt.HashPassword(password));
        cmd.Parameters.AddWithValue("@f", fullName.Trim());
        cmd.Parameters.AddWithValue("@r", role);
        cmd.ExecuteNonQuery();
    }

    public AppUser? GetUserById(int userId)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        const string sql = """
            SELECT user_id, username, email, full_name, role, is_active, created_at
            FROM app_users WHERE user_id = @id LIMIT 1
            """;
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", userId);
        using var r = cmd.ExecuteReader();
        return r.Read() ? MapReader(r) : null;
    }

    public void UpdateAccount(int userId, string fullName, string email, string? newPasswordOrNull, string role, bool isActive)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        if (string.IsNullOrEmpty(newPasswordOrNull))
        {
            const string sql = """
                UPDATE app_users
                SET full_name = @f, email = @e, role = @r, is_active = @a
                WHERE user_id = @id
                """;
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@f", fullName.Trim());
            cmd.Parameters.AddWithValue("@e", email.Trim());
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@a", isActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }
        else
        {
            const string sql = """
                UPDATE app_users
                SET full_name = @f, email = @e, password_hash = @p, role = @r, is_active = @a
                WHERE user_id = @id
                """;
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@f", fullName.Trim());
            cmd.Parameters.AddWithValue("@e", email.Trim());
            cmd.Parameters.AddWithValue("@p", BCrypt.Net.BCrypt.HashPassword(newPasswordOrNull));
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@a", isActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }
    }

    public void SetActive(int userId, bool active)
    {
        using var conn = DatabaseConnection.CreateConnection();
        conn.Open();
        const string sql = "UPDATE app_users SET is_active = @a WHERE user_id = @id";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@a", active ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.ExecuteNonQuery();
    }

    private static AppUser MapReader(MySqlDataReader r)
    {
        return new AppUser
        {
            UserId = r.GetInt32("user_id"),
            Username = r.GetString("username"),
            Email = r.GetString("email"),
            FullName = r.GetString("full_name"),
            Role = r.GetString("role"),
            IsActive = r.GetInt32("is_active") != 0,
            CreatedAt = r.GetDateTime("created_at")
        };
    }

    private static AppUser MapReaderPublic(MySqlDataReader r) => MapReader(r);
}
