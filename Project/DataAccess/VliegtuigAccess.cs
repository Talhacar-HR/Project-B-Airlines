using Dapper;
using Microsoft.Data.Sqlite;

public class VliegtuigAccess
{
    private string Table = "Vliegtuig";
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    public List<VliegtuigModel> GetAll()
    {
        string sql = $"SELECT ID, BaggageRuimte, Model, Merk FROM {Table} WHERE Actief = 1 ORDER BY ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VliegtuigModel> planes = connection.Query<VliegtuigModel>(sql).ToList();

        return planes;
    }

    public bool Exists(int id)
    {
        string sql = $"SELECT EXISTS(SELECT 1 FROM {Table} WHERE ID = @Id AND Actief = 1)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int count = connection.QueryFirst<int>(sql, new { Id = id });

        return count > 0;
    }

    public VliegtuigModel? GetById(int id)
    {
        string sql = $"SELECT ID, BaggageRuimte, Model, Merk FROM {Table} WHERE ID = @Id";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VliegtuigModel> planes = connection.Query<VliegtuigModel>(sql, new { Id = id }).ToList();

        if (planes.Count == 0)
            return null;

        return planes[0];
    }

    public bool Deactiveer(int id)
    {
        // Zet Actief op 0 bij het gekozen vliegtuig.
        string sql = $"UPDATE {Table} SET Actief = 0 WHERE ID = @Id AND Actief = 1";

        // Maakt verbinding met de database.
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        // Voert de query uit en telt hoeveel rijen zijn veranderd
        int rowsAffected = connection.Execute(sql, new { Id = id });

        // Geeft true terug als een vliegtuig is gedeactiveerd.
        return rowsAffected > 0;
    }
}
