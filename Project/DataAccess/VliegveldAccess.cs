using Dapper;
using Microsoft.Data.Sqlite;

public class VliegveldAccess
{
    private string Table = "Vliegveld";
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    public void Add(VliegveldModel airport)
    {
        string sql = $"INSERT INTO {Table} (Naam, Stad, Land, Afkorting) VALUES (@Naam, @Stad, @Land, @Afkorting)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        connection.Execute(sql, airport);
    }

    public bool Update(VliegveldModel airport)
    {
        string sql = $"UPDATE {Table} SET Naam = @Naam, Stad = @Stad, Land = @Land, Afkorting = @Afkorting WHERE ID = @ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int rowsAffected = connection.Execute(sql, airport);

        return rowsAffected >= 1;
    }

    public bool Exists(int id)
    {
        string sql = $"SELECT EXISTS(SELECT 1 FROM {Table} WHERE ID = @Id)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int count = connection.QueryFirst<int>(sql, new { Id = id });

        return count > 0;
    }

    public List<VliegveldModel> GetAll()
    {
        string sql = $"SELECT ID, Naam, Stad, Land, Afkorting FROM {Table} WHERE Actief = 1 ORDER BY ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VliegveldModel> airports = connection.Query<VliegveldModel>(sql).ToList();

        return airports;
    }

    public VliegveldModel? GetById(int id)
    {
        // Haalt alleen actieve vliegvelden op uit de database.
        string sql = $"SELECT ID, Naam, Stad, Land, Afkorting FROM {Table} WHERE ID = @Id AND Actief = 1";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VliegveldModel> airports = connection.Query<VliegveldModel>(sql, new { Id = id }).ToList();

        if (airports.Count == 0)
            return null;

        return airports[0];
    }
    public bool Deactiveer(int id)
    {
        string sql = $"UPDATE {Table} SET Actief = 0 WHERE ID = @Id"; 
        // update het vliegveld tabel door het op inactief te zetten, aan de hand van het id
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int rowsAffected = connection.Execute(sql, new{Id = id}); // voert de query uit

        return rowsAffected >= 1; // geeft true terug als >= aan 1
    }
}
