namespace UnitTests;

[TestClass]
public sealed class PassagierHergebruikTests
{
    // Gebruikers 4 en 5 bestaan in de test database
    private const int EigenAccount = 4;
    private const int AnderAccount = 5;

    [TestMethod]
    public void GetMijnPassagiers_NieuwePassagier_StaatInLijst()
    {
        // Arrange
        PassagierLogic logic = new();
        PassagierModel passagier = MaakPassagier();
        logic.Add(passagier);

        // Act
        List<PassagierModel> lijst = logic.GetMijnPassagiers(EigenAccount);

        // Assert
        Assert.IsTrue(lijst.Any(p => p.ID == passagier.ID));
    }

    [TestMethod]
    [DataRow(0)] // geen account
    [DataRow(-1)] // negatief
    public void GetMijnPassagiers_OngeldigAccount_LegeLijst(int gebruikerId)
    {
        // Arrange
        PassagierLogic logic = new();

        // Act
        List<PassagierModel> lijst = logic.GetMijnPassagiers(gebruikerId);

        // Assert
        Assert.AreEqual(0, lijst.Count);
    }

    [TestMethod]
    public void Update_EigenPassagierGeldig_True()
    {
        // Arrange
        PassagierLogic logic = new();
        PassagierModel passagier = MaakPassagier();
        logic.Add(passagier);
        passagier.Telefoonnummer = "0687654321";

        // Act
        bool uitkomst = logic.Update(passagier, EigenAccount);

        // Assert
        Assert.IsTrue(uitkomst);
    }

    [TestMethod]
    [DataRow("", "jan@test.nl")] // naam leeg
    [DataRow("Jan", "geen-email")] // ongeldige e-mail
    public void Update_OngeldigeGegevens_False(string naam, string email)
    {
        // Arrange
        PassagierLogic logic = new();
        PassagierModel passagier = MaakPassagier();
        logic.Add(passagier);
        passagier.Naam = naam;
        passagier.Email = email;

        // Act
        bool uitkomst = logic.Update(passagier, EigenAccount);

        // Assert
        Assert.IsFalse(uitkomst);
    }

    [TestMethod]
    public void Update_PassagierVanAnderAccount_False()
    {
        // Arrange
        PassagierLogic logic = new();
        PassagierModel passagier = MaakPassagier();
        logic.Add(passagier);

        // Act
        bool uitkomst = logic.Update(passagier, AnderAccount);

        // Assert
        Assert.IsFalse(uitkomst);
    }

    [TestMethod]
    public void Verwijder_EigenPassagier_NietMeerInLijst()
    {
        // Arrange
        PassagierLogic logic = new();
        PassagierModel passagier = MaakPassagier();
        logic.Add(passagier);

        // Act
        bool uitkomst = logic.Verwijder(passagier.ID, EigenAccount);

        // Assert
        Assert.IsTrue(uitkomst);
        Assert.IsFalse(logic.GetMijnPassagiers(EigenAccount).Any(p => p.ID == passagier.ID));
    }

    [TestMethod]
    public void Verwijder_PassagierVanAnderAccount_False()
    {
        // Arrange
        PassagierLogic logic = new();
        PassagierModel passagier = MaakPassagier();
        logic.Add(passagier);

        // Act
        bool uitkomst = logic.Verwijder(passagier.ID, AnderAccount);

        // Assert
        Assert.IsFalse(uitkomst);
    }

    [TestMethod]
    public void Verwijder_PassagierBestaatNiet_False()
    {
        // Arrange
        PassagierLogic logic = new();

        // Act
        bool uitkomst = logic.Verwijder(-1, EigenAccount);

        // Assert
        Assert.IsFalse(uitkomst);
    }

    private static PassagierModel MaakPassagier()
    {
        return new PassagierModel
        {
            GebruikerID = EigenAccount,
            Naam = "Jan",
            Achternaam = "Jansen",
            Email = "jan@test.nl",
            PaspoortNummer = "NL1234567",
            GeboorteDatum = "12-05-1990",
            Telefoonnummer = "0612345678",
            PaspoortVerloopDatum = "01-01-2035"
        };
    }
}
