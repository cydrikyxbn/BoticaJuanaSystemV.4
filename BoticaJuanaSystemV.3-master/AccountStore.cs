using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace BoticaJuanaSystem;

public sealed class UserAccount
{
    public UserAccount(int id, string username, string password, string email, bool isAdmin, DateTime createdAt)
    {
        Id = id;
        Username = username;
        Password = password;
        Email = email;
        IsAdmin = isAdmin;
        CreatedAt = createdAt;
    }

    public int Id { get; }
    public string Username { get; }
    public string Password { get; }
    public string Email { get; }
    public bool IsAdmin { get; }
    public DateTime CreatedAt { get; }
}

internal static class AccountStore
{
    private const string DatabaseName = "BoticaJuanaSystemDb";
    private const string DefaultAdminUsername = "admin";
    private const string DefaultAdminPassword = "admin123";
    private const string DefaultAdminEmail = "admin@boticajuana.com";
    private static readonly string MasterConnectionString =
        @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";
    private static readonly string AppConnectionString =
        $@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog={DatabaseName};Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True;";

    public static int UserCount => GetUserCount();

    public static void InitializeDatabase()
    {
        using SqlConnection masterConnection = new(MasterConnectionString);
        masterConnection.Open();

        using (SqlCommand createDatabaseCommand = new(
                   $"""
                    IF DB_ID(N'{DatabaseName}') IS NULL
                    BEGIN
                        CREATE DATABASE [{DatabaseName}];
                    END
                    """,
                   masterConnection))
        {
            createDatabaseCommand.ExecuteNonQuery();
        }

        using SqlConnection appConnection = new(AppConnectionString);
        appConnection.Open();

        using (SqlCommand createTableCommand = new(
                   """
                    IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
                    BEGIN
                        CREATE TABLE dbo.Users
                        (
                            Id INT IDENTITY(1,1) PRIMARY KEY,
                            Username NVARCHAR(50) NOT NULL UNIQUE,
                            [Password] NVARCHAR(255) NOT NULL,
                            Email NVARCHAR(255) NOT NULL UNIQUE,
                            IsAdmin BIT NOT NULL DEFAULT 0,
                            CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
                        );
                    END
                    """,
                   appConnection))
        {
            createTableCommand.ExecuteNonQuery();
        }

        using SqlCommand seedAdminCommand = new(
            """
            IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = @Username)
            BEGIN
                INSERT INTO dbo.Users (Username, [Password], Email, IsAdmin)
                VALUES (@Username, @Password, @Email, 1);
            END
            """,
            appConnection);
        seedAdminCommand.Parameters.AddWithValue("@Username", DefaultAdminUsername);
        seedAdminCommand.Parameters.AddWithValue("@Password", DefaultAdminPassword);
        seedAdminCommand.Parameters.AddWithValue("@Email", DefaultAdminEmail);
        seedAdminCommand.ExecuteNonQuery();
    }

    public static bool TryLogin(string username, string password, out UserAccount? account, out string errorMessage)
    {
        account = null;

        using SqlConnection connection = new(AppConnectionString);
        connection.Open();

        using SqlCommand command = new(
            """
            SELECT TOP 1 Id, Username, [Password], Email, IsAdmin, CreatedAt
            FROM dbo.Users
            WHERE Username = @Username AND [Password] = @Password
            """,
            connection);
        command.Parameters.AddWithValue("@Username", username);
        command.Parameters.AddWithValue("@Password", password);

        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            errorMessage = "Invalid username or password.";
            return false;
        }

        account = MapUser(reader);
        errorMessage = string.Empty;
        return true;
    }

    public static bool TryRegister(
        string username,
        string email,
        string password,
        string confirmPassword,
        out string errorMessage)
    {
        username = username.Trim();
        email = email.Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            errorMessage = "Username is required.";
            return false;
        }

        if (!Regex.IsMatch(username, "^[a-zA-Z0-9_]{4,20}$"))
        {
            errorMessage = "Username must be 4 to 20 characters and use letters, numbers, or underscore only.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            errorMessage = "Email is required.";
            return false;
        }

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            errorMessage = "Enter a valid email address.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Password is required.";
            return false;
        }

        if (password.Length < 8)
        {
            errorMessage = "Password must be at least 8 characters.";
            return false;
        }

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            errorMessage = "Password must contain at least one letter and one number.";
            return false;
        }

        if (password != confirmPassword)
        {
            errorMessage = "Password and confirm password do not match.";
            return false;
        }

        using SqlConnection connection = new(AppConnectionString);
        connection.Open();

        using (SqlCommand duplicateCheckCommand = new(
                   """
                    SELECT
                        SUM(CASE WHEN Username = @Username THEN 1 ELSE 0 END) AS UsernameMatches,
                        SUM(CASE WHEN Email = @Email THEN 1 ELSE 0 END) AS EmailMatches
                    FROM dbo.Users
                    WHERE Username = @Username OR Email = @Email
                    """,
                   connection))
        {
            duplicateCheckCommand.Parameters.AddWithValue("@Username", username);
            duplicateCheckCommand.Parameters.AddWithValue("@Email", email);

            using SqlDataReader reader = duplicateCheckCommand.ExecuteReader();
            if (reader.Read())
            {
                int usernameMatches = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                int emailMatches = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);

                if (usernameMatches > 0)
                {
                    errorMessage = "That username is already registered.";
                    return false;
                }

                if (emailMatches > 0)
                {
                    errorMessage = "That email is already registered.";
                    return false;
                }
            }
        }

        using SqlCommand insertCommand = new(
            """
            INSERT INTO dbo.Users (Username, [Password], Email, IsAdmin)
            VALUES (@Username, @Password, @Email, 0)
            """,
            connection);
        insertCommand.Parameters.AddWithValue("@Username", username);
        insertCommand.Parameters.AddWithValue("@Password", password);
        insertCommand.Parameters.AddWithValue("@Email", email);
        insertCommand.ExecuteNonQuery();

        errorMessage = string.Empty;
        return true;
    }

    public static bool TryFindByEmail(string email, out UserAccount? account, out string errorMessage)
    {
        email = email.Trim();
        account = null;

        if (string.IsNullOrWhiteSpace(email))
        {
            errorMessage = "Email is required.";
            return false;
        }

        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            errorMessage = "Enter a valid email address.";
            return false;
        }

        using SqlConnection connection = new(AppConnectionString);
        connection.Open();

        using SqlCommand command = new(
            """
            SELECT TOP 1 Id, Username, [Password], Email, IsAdmin, CreatedAt
            FROM dbo.Users
            WHERE Email = @Email
            """,
            connection);
        command.Parameters.AddWithValue("@Email", email);

        using SqlDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            errorMessage = "No account is registered with that email.";
            return false;
        }

        account = MapUser(reader);
        errorMessage = string.Empty;
        return true;
    }

    private static int GetUserCount()
    {
        using SqlConnection connection = new(AppConnectionString);
        connection.Open();

        using SqlCommand command = new("SELECT COUNT(*) FROM dbo.Users", connection);
        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static UserAccount MapUser(SqlDataReader reader)
    {
        return new UserAccount(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetBoolean(4),
            reader.GetDateTime(5));
    }
}
