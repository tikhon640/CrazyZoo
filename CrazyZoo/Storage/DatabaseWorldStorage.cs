using Microsoft.Data.SqlClient;
using CrazyZoo.Core.DTOs;

namespace CrazyZoo.Storage;

public class DatabaseWorldStorage
{
    private const string MasterConnection =
        @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;";

    private const string DatabaseConnection =
        @"Server=(localdb)\MSSQLLocalDB;
          Database=CrazyZooDb;
          Integrated Security=true;";

    public async Task InitializeAsync()
    {
        await using var connection =
            new SqlConnection(MasterConnection);

        await connection.OpenAsync();

        var createDb = new SqlCommand(
        """
        IF DB_ID('CrazyZooDb') IS NULL
            CREATE DATABASE CrazyZooDb
        """,
        connection);

        await createDb.ExecuteNonQueryAsync();

        await connection.CloseAsync();

        await using var dbConnection =
            new SqlConnection(DatabaseConnection);

        await dbConnection.OpenAsync();

        var createTable = new SqlCommand(
        """
        IF OBJECT_ID('Animals') IS NULL
        CREATE TABLE Animals
        (
            Id UNIQUEIDENTIFIER PRIMARY KEY,
            Type NVARCHAR(50),
            Name NVARCHAR(50),
            Energy INT
        )
        """,
        dbConnection);

        await createTable.ExecuteNonQueryAsync();
    }

    public async Task SaveAsync(WorldDto world)
    {
        await using var connection =
            new SqlConnection(DatabaseConnection);

        await connection.OpenAsync();

        var clearTable = new SqlCommand(
            "DELETE FROM Animals",
            connection);

        await clearTable.ExecuteNonQueryAsync();

        foreach (var animal in world.Animals)
        {
            var command = new SqlCommand(
            """
            INSERT INTO Animals
            (Id, Type, Name, Energy)
            VALUES
            (@Id, @Type, @Name, @Energy)
            """,
            connection);

            command.Parameters.AddWithValue(
                "@Id",
                animal.Id);

            command.Parameters.AddWithValue(
                "@Type",
                animal.Type);

            command.Parameters.AddWithValue(
                "@Name",
                animal.Name);

            command.Parameters.AddWithValue(
                "@Energy",
                animal.Energy);

            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<WorldDto> LoadAsync()
    {
        var world = new WorldDto();

        await using var connection =
            new SqlConnection(DatabaseConnection);

        await connection.OpenAsync();

        var command =
            new SqlCommand(
                "SELECT * FROM Animals",
                connection);

        var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            world.Animals.Add(
                new AnimalDto
                {
                    Id = reader.GetGuid(0),
                    Type = reader.GetString(1),
                    Name = reader.GetString(2),
                    Energy = reader.GetInt32(3)
                });
        }

        return world;
    }
}