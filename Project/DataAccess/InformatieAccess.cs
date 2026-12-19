using Dapper;
using Microsoft.Data.Sqlite;

public class InformatieAccess
{
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    // Haalt de details van een vlucht op, met vliegvelden en vliegtuig
    public VluchtInformatieModel? GetVluchtInformatie(int vluchtId)
    {
        string sql = @"
            SELECT Vlucht.VluchtNummer,
                Vertrek.Stad || ' - ' || Vertrek.Naam AS Vertrek,
                Aankomst.Stad || ' - ' || Aankomst.Naam AS Aankomst,
                Vlucht.VertrekDatum, Vlucht.VertrekTijd, Vlucht.Vluchtduur,
                Vliegtuig.Model AS VliegtuigModel, Vliegtuig.Merk AS VliegtuigMerk
            FROM Vlucht
                JOIN Vliegveld AS Vertrek ON Vlucht.VertrekLocatie = Vertrek.ID
                JOIN Vliegveld AS Aankomst ON Vlucht.AankomstLocatie = Aankomst.ID
                JOIN Vliegtuigen ON Vlucht.VliegtuigenID = Vliegtuigen.ID
                JOIN Vliegtuig ON Vliegtuigen.VliegtuigID = Vliegtuig.ID
            WHERE Vlucht.ID = @Id";
        using SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        return connection.QueryFirstOrDefault<VluchtInformatieModel>(sql, new { Id = vluchtId });
    }
}
