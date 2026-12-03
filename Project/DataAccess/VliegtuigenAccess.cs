using Dapper;
using Microsoft.Data.Sqlite;

public class VliegtuigenAccess
{
    private string Table = "Vliegtuigen";
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    public List<VliegtuigenModel> GetAll()
    {
        string sql = $"SELECT ID, VliegtuigID, StaartNummer, HuidigeLocatie FROM {Table} ORDER BY ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VliegtuigenModel> vliegtuigen = connection.Query<VliegtuigenModel>(sql).ToList();

        return vliegtuigen;
    }

    public bool CheckStaartNummer(string staartnummer)
    {
        string sql = $"SELECT EXISTS(SELECT 1 FROM {Table} WHERE Staartnummer = @Staartnummer)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int count = connection.QueryFirst<int>(sql, new { Staartnummer = staartnummer });

        return count > 0;
    }

    public void Add(VliegtuigenModel plane)
    {
        string sql = $"INSERT INTO {Table} (VliegtuigID, Staartnummer, HuidigeLocatie) VALUES (@VliegtuigID, @Staartnummer, @HuidigeLocatie)";
        using SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        connection.Execute(sql, plane);
    }

    public bool Update(VliegtuigenModel plane)
    {
        string sql = $"UPDATE {Table} SET VliegtuigID = @VliegtuigID, Staartnummer = @Staartnummer, HuidigeLocatie = @HuidigeLocatie WHERE ID = @ID";
        using SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int rowsAffected = connection.Execute(sql, plane);

        return rowsAffected >= 1;
    }
}
