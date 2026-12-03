using Dapper;
using Microsoft.Data.Sqlite;

public class VliegtuigenAccess
{
    private string Table = "Vliegtuigen";
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    public List<VliegtuigenModel> ShowAll()
    {
        string sql = $"SELECT ID, VliegtuigID, StaartNummer, HuidigeLocatie FROM {Table} ORDER BY ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VliegtuigenModel> vliegtuigen = connection.Query<VliegtuigenModel>(sql).ToList();

        return vliegtuigen;
    }
}
