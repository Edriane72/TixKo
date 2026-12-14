using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using TixKo.Data;
using TixKo.Models;

namespace TixKo.Tests;

public sealed class SqliteTestDb : IDisposable
{
    private readonly SqliteConnection _connection;
    public ApplicationDbContext Context { get; }

    public SqliteTestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
        EnsureSqliteRowVersionDefaults(_connection);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }

    private static void EnsureSqliteRowVersionDefaults(SqliteConnection connection)
    {
        connection.ExecuteNonQuery("PRAGMA foreign_keys = OFF;");

        var tables = new List<(string Name, string Sql)>();
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = "SELECT name, sql FROM sqlite_master WHERE type = 'table' AND sql IS NOT NULL;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                tables.Add((reader.GetString(0), reader.GetString(1)));
            }
        }

        foreach (var (name, sql) in tables)
        {
            if (!sql.Contains("RowVersion", StringComparison.OrdinalIgnoreCase))
                continue;

            var updatedSql = Regex.Replace(
                sql,
                @"(""RowVersion""|\[RowVersion\]|RowVersion)\s+(BLOB|INTEGER|NUMERIC|VARBINARY)([^\n,)]*?)NOT NULL(?![^\n,)]*DEFAULT)",
                match =>
                {
                    var col = match.Groups[1].Value;
                    var colType = match.Groups[2].Value;
                    var middle = match.Groups[3].Value;
                    var defaultVal = colType.Equals("INTEGER", StringComparison.OrdinalIgnoreCase) ? "0" : "X'0000000000000001'";
                    return $"{col} {colType}{middle}NOT NULL DEFAULT {defaultVal}";
                },
                RegexOptions.IgnoreCase);

            if (updatedSql == sql)
                continue;

            var tempName = $"__tmp_{name}_{Guid.NewGuid():N}";
            var tempCreateSql = Regex.Replace(
                updatedSql,
                $@"CREATE TABLE\s+(""?)({Regex.Escape(name)})\1",
                $"CREATE TABLE \"{tempName}\"",
                RegexOptions.IgnoreCase);

            connection.ExecuteNonQuery(tempCreateSql);
            connection.ExecuteNonQuery($"INSERT INTO \"{tempName}\" SELECT * FROM \"{name}\";");
            connection.ExecuteNonQuery($"DROP TABLE \"{name}\";");

            var finalCreateSql = Regex.Replace(
                updatedSql,
                $@"CREATE TABLE\s+(""?)({Regex.Escape(name)})\1",
                $"CREATE TABLE \"{name}\"",
                RegexOptions.IgnoreCase);

            connection.ExecuteNonQuery(finalCreateSql);
            connection.ExecuteNonQuery($"INSERT INTO \"{name}\" SELECT * FROM \"{tempName}\";");
            connection.ExecuteNonQuery($"DROP TABLE \"{tempName}\";");
        }

        connection.ExecuteNonQuery("PRAGMA foreign_keys = ON;");
    }
}

internal static class SqliteConnectionExtensions
{
    public static void ExecuteNonQuery(this SqliteConnection connection, string sql)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
    }
}

public static class IdentityTestHelpers
{
    public static Mock<UserManager<ApplicationUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Mock.Of<IOptions<IdentityOptions>>(),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            Mock.Of<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
    }

    public static Mock<SignInManager<ApplicationUser>> CreateSignInManagerMock(
        UserManager<ApplicationUser> userManager)
    {
        var contextAccessor = new Mock<IHttpContextAccessor>();
        contextAccessor.Setup(x => x.HttpContext).Returns(new DefaultHttpContext());

        var claimsFactory = new Mock<IUserClaimsPrincipalFactory<ApplicationUser>>();

        return new Mock<SignInManager<ApplicationUser>>(
            userManager,
            contextAccessor.Object,
            claimsFactory.Object,
            Mock.Of<IOptions<IdentityOptions>>(),
            Mock.Of<ILogger<SignInManager<ApplicationUser>>>(),
            Mock.Of<IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>());
    }
}