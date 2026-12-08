using Dapper;
using Microsoft.Data.Sqlite;

namespace UnitTests;


[TestClass]
public sealed class VliegtuigOverzichtTests
{
    private string _connectionString = "Data Source=" + Path.Combine(AppContext.BaseDirectory, "DataSources", "ApplicatieDB.db");


    [TestInitialize]
    public void ZetTestDataKlaar()
    {
        using (SqliteConnection connection = new SqliteConnection(_connectionString))
        {
            connection.Open();

            connection.Execute("DELETE FROM ReserveringsStoel");
            connection.Execute("DELETE FROM Reservering");
            connection.Execute("DELETE FROM Passagier");
            connection.Execute("DELETE FROM Stoel");
            connection.Execute("DELETE FROM Vlucht WHERE VliegtuigenID IN (1, 2)");

            connection.Execute("UPDATE Vliegtuig SET Merk = 'Airbus', Model = 'Airbus A330-200' WHERE ID = 1");
            connection.Execute("INSERT OR REPLACE INTO Vliegtuigen (ID, VliegtuigID, Staartnummer, HuidigeLocatie) VALUES (1, 1, 'AA0001', 1)");
            connection.Execute("INSERT OR REPLACE INTO Vliegtuigen (ID, VliegtuigID, Staartnummer, HuidigeLocatie) VALUES (2, 1, 'AA0002', 3)");

            connection.Execute("INSERT INTO Stoel (ID, VliegtuigID, StoelNummer, RijNummer, StoelKlasse) VALUES (2, 1, '1A', '1', 1)");
            connection.Execute("INSERT INTO Stoel (ID, VliegtuigID, StoelNummer, RijNummer, StoelKlasse) VALUES (3, 1, '1B', '1', 1)");
            connection.Execute("INSERT INTO Stoel (ID, VliegtuigID, StoelNummer, RijNummer, StoelKlasse) VALUES (4, 1, '1C', '1', 1)");
            connection.Execute("INSERT INTO Stoel (ID, VliegtuigID, StoelNummer, RijNummer, StoelKlasse) VALUES (5, 1, '2A', '2', 1)");

            connection.Execute("INSERT INTO Vlucht (ID, VliegtuigenID, VertrekLocatie, AankomstLocatie, VertrekDatum, VertrekTijd, Vertraging, VluchtNummer, Prijs, Vluchtduur) VALUES (20, 1, '1', '3', '04-12-2027', '10:00', '0', 2020, 100, 120)");
            connection.Execute("INSERT INTO Vlucht (ID, VliegtuigenID, VertrekLocatie, AankomstLocatie, VertrekDatum, VertrekTijd, Vertraging, VluchtNummer, Prijs, Vluchtduur) VALUES (21, 1, '3', '1', '05-12-2027', '10:00', '0', 2021, 100, 120)");

            connection.Execute("INSERT OR REPLACE INTO Gebruikers (ID, Admin, Email, Gebruikersnaam, Wachtwoord) VALUES (2, 0, 'deniz@outlook.com', 'deniz@outlook.com', 'denizbaba')");
            connection.Execute("INSERT INTO Passagier (ID, GebruikerID, Naam, Achternaam, Email, PaspoortNummer, GeboorteDatum, Telefoonnummer, PaspoortVerloopDatum) VALUES (1, 2, 'Jan', 'Jansen', 'jan@test.nl', 'NL1111111', '01-01-1990', '0611111111', '01-01-2030')");

            connection.Execute("INSERT INTO Reservering (ID, GebruikersID, VluchtID, Status, BoekingsCode, AanmaakDatum, LaatsteWijziging) VALUES (1, 2, 20, 'Bevestigd', 100001, '01-11-2026 10:00', '01-11-2026 10:00')");
            connection.Execute("INSERT INTO ReserveringsStoel (PassagierID, ReserveringID, StoelID) VALUES (1, 1, 2)");
            connection.Execute("INSERT INTO ReserveringsStoel (PassagierID, ReserveringID, StoelID) VALUES (1, 1, 3)");

            connection.Execute("INSERT INTO Reservering (ID, GebruikersID, VluchtID, Status, BoekingsCode, AanmaakDatum, LaatsteWijziging) VALUES (2, 2, 20, 'Geannuleerd', 100002, '01-11-2026 10:00', '01-11-2026 10:00')");
            connection.Execute("INSERT INTO ReserveringsStoel (PassagierID, ReserveringID, StoelID) VALUES (1, 2, 4)");
        }
    }


    [TestMethod]
    [DataRow("AA0001", 1)]
    [DataRow("AA0002", 2)]
    public void GetByStaartNummer_Bestaat_JuistVliegtuig(string staartNummer, int verwachtId)
    {
        VliegtuigenAccess access = new VliegtuigenAccess();

        VliegtuigenModel? vliegtuig = access.GetByStaartNummer(staartNummer);

        Assert.IsNotNull(vliegtuig);
        Assert.AreEqual(verwachtId, vliegtuig.ID);
    }


    [TestMethod]
    public void GetByStaartNummer_Onbekend_Null()
    {
        VliegtuigenAccess access = new VliegtuigenAccess();

        VliegtuigenModel? vliegtuig = access.GetByStaartNummer("XX9999");

        Assert.IsNull(vliegtuig);
    }


    [TestMethod]
    public void GetByVliegtuigenId_Vliegtuig_AlleenEigenVluchten()
    {
        VluchtAccess access = new VluchtAccess();

        List<VluchtModel> vluchten = access.GetByVliegtuigenId(1);

        List<int> ids = new List<int>();
        foreach (VluchtModel vlucht in vluchten)
        {
            Assert.AreEqual(1, vlucht.VliegtuigenID);
            ids.Add(vlucht.ID);
        }
        Assert.IsTrue(ids.Contains(20));
        Assert.IsTrue(ids.Contains(21));
    }


    [TestMethod]
    [DataRow("")]
    [DataRow("XX9999")]
    public void GetVliegtuigOverzicht_OnbekendStaartnummer_Null(string staartNummer)
    {
        VliegtuigLogic logic = new VliegtuigLogic();

        VliegtuigOverzichtModel? overzicht = logic.GetVliegtuigOverzicht(staartNummer);

        Assert.IsNull(overzicht);
    }


    [TestMethod]
    public void GetVliegtuigOverzicht_KleineLetters_Gevonden()
    {
        VliegtuigLogic logic = new VliegtuigLogic();

        VliegtuigOverzichtModel? overzicht = logic.GetVliegtuigOverzicht(" aa0001 ");

        Assert.IsNotNull(overzicht);
        Assert.AreEqual("AA0001", overzicht.Vliegtuig.Staartnummer);
        Assert.AreEqual("Airbus A330-200", overzicht.Type.Model);
    }


    [TestMethod]
    public void GetVliegtuigOverzicht_Vluchten_NamenVanLocaties()
    {
        VliegtuigLogic logic = new VliegtuigLogic();

        VliegtuigOverzichtModel? overzicht = logic.GetVliegtuigOverzicht("AA0001");

        Assert.IsNotNull(overzicht);
        VliegtuigVluchtModel vlucht = overzicht.Vluchten.Find(item => item.Vlucht.ID == 20)!;
        Assert.AreEqual("Istanbul Airport", vlucht.Van);
        Assert.AreEqual("Amsterdam Airport Schiphol", vlucht.Naar);
    }


    [TestMethod]
    public void GetVliegtuigOverzicht_ElkeVlucht_BezetPlusVrijIsTotaal()
    {
        VliegtuigLogic logic = new VliegtuigLogic();

        VliegtuigOverzichtModel? overzicht = logic.GetVliegtuigOverzicht("AA0001");

        Assert.IsNotNull(overzicht);
        Assert.IsTrue(overzicht.Vluchten.Count >= 2);
        foreach (VliegtuigVluchtModel vlucht in overzicht.Vluchten)
        {
            Assert.AreEqual(4, vlucht.Totaal);
            Assert.AreEqual(vlucht.Totaal, vlucht.Bezet + vlucht.Vrij);
        }
    }


    [TestMethod]
    [DataRow(20, 2)]
    [DataRow(21, 0)]
    public void GetVliegtuigOverzicht_Geannuleerd_TeltNietMee(int vluchtId, int verwachtBezet)
    {
        VliegtuigLogic logic = new VliegtuigLogic();

        VliegtuigOverzichtModel? overzicht = logic.GetVliegtuigOverzicht("AA0001");

        Assert.IsNotNull(overzicht);
        VliegtuigVluchtModel vlucht = overzicht.Vluchten.Find(item => item.Vlucht.ID == vluchtId)!;
        Assert.AreEqual(verwachtBezet, vlucht.Bezet);
    }


    [TestMethod]
    public void GetVliegtuigOverzicht_ZonderVluchten_LegeLijst()
    {
        VliegtuigLogic logic = new VliegtuigLogic();

        VliegtuigOverzichtModel? overzicht = logic.GetVliegtuigOverzicht("AA0002");

        Assert.IsNotNull(overzicht);
        Assert.AreEqual(0, overzicht.Vluchten.Count);
    }


    [TestMethod]
    public void GetPlattegrondVoorVliegtuig_ZonderVlucht_AlleStoelenBeschikbaar()
    {
        StoelkaartLogic logic = new StoelkaartLogic();

        List<PlattegrondRijModel> plattegrond = logic.GetPlattegrondVoorVliegtuig(1);

        int aantal = 0;
        foreach (PlattegrondRijModel rij in plattegrond)
        {
            foreach (PlattegrondStoelModel stoel in rij.Stoelen)
            {
                Assert.AreEqual("Beschikbaar", stoel.Status);
                aantal += 1;
            }
        }
        Assert.AreEqual(4, aantal);
    }


    [TestMethod]
    [DataRow(2, "Bezet")]
    [DataRow(3, "Bezet")]
    [DataRow(4, "Beschikbaar")]
    [DataRow(5, "Beschikbaar")]
    public void GetPlattegrond_VluchtMetGeannuleerd_JuisteStatus(int stoelId, string verwachteStatus)
    {
        StoelkaartLogic logic = new StoelkaartLogic();

        List<PlattegrondRijModel> plattegrond = logic.GetPlattegrond(20);

        string status = "";
        foreach (PlattegrondRijModel rij in plattegrond)
        {
            foreach (PlattegrondStoelModel stoel in rij.Stoelen)
            {
                if (stoel.Stoel.ID == stoelId)
                {
                    status = stoel.Status;
                }
            }
        }
        Assert.AreEqual(verwachteStatus, status);
    }
}
