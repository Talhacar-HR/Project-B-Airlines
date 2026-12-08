using Microsoft.Data.Sqlite;
using Dapper;

public class PassagierAccess
{
    private static readonly string DatabaseLoc = Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");

    public int Add(PassagierModel passagier)
    {
        string sql = @"
            INSERT INTO Passagier
                (GebruikerID, Naam, Achternaam, Email, PaspoortNummer, GeboorteDatum, Telefoonnummer, PaspoortVerloopDatum)
            VALUES
                (@GebruikerID, @Naam, @Achternaam, @Email, @PaspoortNummer, @GeboorteDatum, @Telefoonnummer, @PaspoortVerloopDatum)";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        connection.Execute(sql, passagier);

        int id = connection.QueryFirst<int>("SELECT last_insert_rowid()");

        return id;
    }

    public PassagierModel? GetById(int id)
    {
        string sql = @"
            SELECT ID, GebruikerID, Naam, Achternaam, Email, PaspoortNummer,
                   GeboorteDatum, Telefoonnummer, PaspoortVerloopDatum
            FROM Passagier
            WHERE ID = @Id";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        List<PassagierModel> passengers = connection.Query<PassagierModel>(sql, new { Id = id }).ToList();

        if (passengers.Count == 0)
            return null;

        return passengers[0];
    }

    // Alle passagiers die aan een account gekoppeld zijn
    public List<PassagierModel> GetByGebruikerId(int gebruikerId)
    {
        string sql = @"
            SELECT ID, GebruikerID, Naam, Achternaam, Email, PaspoortNummer,
                   GeboorteDatum, Telefoonnummer, PaspoortVerloopDatum
            FROM Passagier
            WHERE GebruikerID = @GebruikerId";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        return connection.Query<PassagierModel>(sql, new { GebruikerId = gebruikerId }).ToList();
    }

    // Past de gegevens van een passagier aan, geeft true als het gelukt is
    public bool Update(PassagierModel passagier)
    {
        string sql = @"
            UPDATE Passagier
            SET Naam = @Naam,
                Achternaam = @Achternaam,
                Email = @Email,
                PaspoortNummer = @PaspoortNummer,
                GeboorteDatum = @GeboorteDatum,
                Telefoonnummer = @Telefoonnummer,
                PaspoortVerloopDatum = @PaspoortVerloopDatum
            WHERE ID = @ID";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        return connection.Execute(sql, passagier) > 0;
    }

    // Haalt een passagier van het account af, oude reserveringen blijven bestaan
    public bool Ontkoppel(int id)
    {
        string sql = "UPDATE Passagier SET GebruikerID = NULL WHERE ID = @Id";
        SqliteConnection connection = new($"Data Source={DatabaseLoc}");

        return connection.Execute(sql, new { Id = id }) > 0;
    }
}