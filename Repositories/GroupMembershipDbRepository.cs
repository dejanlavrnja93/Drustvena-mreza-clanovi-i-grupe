using System.Globalization;
using DrustvenaMreza.Models;
using Microsoft.Data.Sqlite;

namespace DrustvenaMreza.Repositories;

public class GroupMembershipDbRepository
{
    private readonly string _connectionString;

    public GroupMembershipDbRepository(
        IWebHostEnvironment environment,
        IConfiguration configuration)
    {
        string connectionString = configuration["ConnectionString:SqLiteConnection"]
        ??throw new InvalidOperationException(
            "Nedostaje podešavanje ConnectionString:SQLiteConnection.");

        var settings = new SqliteConnectionStringBuilder(connectionString);
        settings.DataSource = Path.GetFullPath(
            settings.DataSource,environment.ContentRootPath);
        settings.Mode = SqliteOpenMode.ReadWrite;
        settings.ForeignKeys = true;

        _connectionString = settings.ToString();
    }

    public (Grupa Grupa, List<Korisnik> Clanovi)? GetGroupWithMembers(int groupId)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText="""
            SELECT g.Id, g.Name, G.CreationDate,
                    u.Id, u.UserName, u.Name, u.Surname, u.Birthday
            FROM Groups g
            LEFT JOIN GroupMemberships gm ON gm.GroupId = g.Id
            LEFT JOIN Users u ON u.Id = gm.UserId
            WHERE g.Id = @grupaId
            ORDER BY u.Id;
            """;
        command.Parameters.AddWithValue("@grupaId", groupId);

        using var reader = command.ExecuteReader();

        if(!reader.Read())
        {
            return null;
        }

        var grupa = new Grupa(
            reader.GetInt32(0),
            reader.GetString(1),
            DateTime.ParseExact(
                reader.GetString(2), "yyyy-MM-dd", CultureInfo.InvariantCulture));
        
        var clanovi = new List<Korisnik>();

        do
        {
            if(!reader.IsDBNull(3))
            {
                clanovi.Add(new Korisnik
                {
                    Id=reader.GetInt32(3),
                    KorisnickoIme = reader.GetString(4),
                    Ime = reader.GetString(5),
                    Prezime = reader.GetString(6),
                    DatumRodjenja = DateOnly.ParseExact(
                        reader.GetString(7), "yyyy-MM-dd", CultureInfo.InvariantCulture)
                });
            }
        }
        while (reader.Read());

        return (grupa, clanovi);
    }

    public bool AddMember (int groupId, int userId)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO GroupMemberships (GroupId, UserId)
            SELECT @groupId, @userId
            WHERE NOT EXISTS (
                SELECT 1
                FROM GroupMemberships
                WHERE GroupId = @groupId and UserId = @userId);
            """;
        command.Parameters.AddWithValue("@groupId", groupId);
        command.Parameters.AddWithValue("@userId", userId);

        return command.ExecuteNonQuery() == 1;
    }

    public bool RemoveMember(int groupId, int userId)
    {
        using var connection = new SqliteConnection (_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM GroupMemberships
            WHERE GroupId = @groupId AND UserId =@userId
            """;
        command.Parameters.AddWithValue("@groupId", groupId);
        command.Parameters.AddWithValue("@userId", userId);

        return command.ExecuteNonQuery()>0;
    }
}