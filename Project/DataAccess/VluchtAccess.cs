using Dapper;
using Microsoft.Data.Sqlite;

public class VluchtAccess
{
    private string Table = "Vlucht";
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    public void Add(VluchtModel flight)
    {
        string sql = $"INSERT INTO {Table} (VliegtuigenID, VertrekLocatie, AankomstLocatie, VertrekDatum, VertrekTijd, Vertraging, VluchtNummer, Prijs, Vluchtduur, Status) VALUES (@VliegtuigenID, @VertrekLocatie, @AankomstLocatie, @VertrekDatum, @VertrekTijd, @Vertraging, @VluchtNummer, @Prijs, @Vluchtduur, @Status)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        connection.Execute(sql, flight);
    }

    public bool Update(VluchtModel flight)
    {
        string sql = $"UPDATE {Table} SET VliegtuigenID = @VliegtuigenID, VertrekLocatie = @VertrekLocatie, AankomstLocatie = @AankomstLocatie, VertrekDatum = @VertrekDatum, VertrekTijd = @VertrekTijd, Vertraging = @Vertraging, VluchtNummer = @VluchtNummer, Prijs = @Prijs, Vluchtduur = @Vluchtduur, Status = @Status WHERE ID = @ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int rowsAffected = connection.Execute(sql, flight);

        return rowsAffected >= 1;
    }

    public bool Exists(int id)
    {
        string sql = $"SELECT EXISTS(SELECT 1 FROM {Table} WHERE ID = @Id AND Actief = 1)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int count = connection.QueryFirst<int>(sql, new { Id = id });

        return count > 0;
    }

    public List<VluchtModel> GetAll()
    {
        string sql = $"SELECT ID, VliegtuigenID, AankomstLocatie, VertrekLocatie, VertrekDatum, VertrekTijd, Vertraging, VluchtNummer, Prijs, Vluchtduur, Status FROM {Table} WHERE Actief = 1  ORDER BY ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VluchtModel> flights = connection.Query<VluchtModel>(sql).ToList();

        return flights;
    }

    public VluchtModel? GetById(int id)
    {
        string sql = $"SELECT ID, VliegtuigenID, AankomstLocatie, VertrekLocatie, VertrekDatum, VertrekTijd, Vertraging, VluchtNummer, Prijs, Vluchtduur, Status FROM {Table} WHERE ID = @Id";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VluchtModel> flights = connection.Query<VluchtModel>(sql, new { Id = id }).ToList();

        if (flights.Count == 0)
            return null;

        return flights[0];
    }

    public List<VluchtModel> GetByVliegtuigenId(int vliegtuigenId)
    {
        string sql = $"SELECT ID, VliegtuigenID, AankomstLocatie, VertrekLocatie, VertrekDatum, VertrekTijd, Vertraging, VluchtNummer, Prijs, Vluchtduur, Status FROM {Table} WHERE VliegtuigenID = @VliegtuigenID ORDER BY ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<VluchtModel> flights = connection.Query<VluchtModel>(sql, new { VliegtuigenID = vliegtuigenId }).ToList();

        return flights;
    }

    public bool VluchtNummerExists(int vluchtNummer, int id)
    {
        string sql = $"SELECT EXISTS(SELECT 1 FROM {Table} WHERE VluchtNummer = @VluchtNummer AND ID != @Id)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int count = connection.QueryFirst<int>(sql, new { VluchtNummer = vluchtNummer, Id = id });

        return count > 0;
    }

    public int AantalVluchtenBijVliegveld(int vliegveldId)
    {
        string sql = $"SELECT COUNT(*) FROM {Table} WHERE (VertrekLocatie = @Id OR AankomstLocatie = @Id) AND Status = 'Gepland'";
        // Telt hoeveel geplande vluchten aan een vliegveld gekoppeld zijn.
         SqliteConnection connection = new($"Data Source={DatabaseLoc}");

         int aantal = connection.QueryFirst<int>(sql,new {Id = vliegveldId});

         return aantal;
    }

    public int AnnuleerVluchtenBijVliegveld(int vliegveldId)
    {
        string sql = $"UPDATE {Table} SET Status = 'Geannuleerd' WHERE VertrekLocatie = @Id OR AankomstLocatie = @Id";
        // update de table waar vertrek of aankomst bekend is en zet status naar gennalueerd
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int aantal = connection.Execute(sql, new { Id = vliegveldId });

        return aantal;
    }
    public bool Deactiveer(int id)
    {
        string sql = $"UPDATE {Table} SET Actief = 0 WHERE ID = @Id AND Actief = 1";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        int rowsAffected = connection.Execute(sql, new { Id = id });

        return rowsAffected > 0;
    }
}
