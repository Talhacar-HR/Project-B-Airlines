namespace UnitTests;

[TestClass]
public sealed class InformatieTests
{
    [TestMethod]
    public void GetVluchtInformatie_BestaandeVlucht_JuisteDetails()
    {
        // Arrange: vlucht met ID 333 is vlucht 80001 in de test database
        InformatieLogic logic = new();

        // Act
        VluchtInformatieModel? informatie = logic.GetVluchtInformatie(333);

        // Assert
        Assert.IsNotNull(informatie);
        Assert.AreEqual(80001, informatie.VluchtNummer);
        Assert.AreEqual(810, informatie.Vluchtduur);
    }

    [TestMethod]
    [DataRow(0)] // geen vlucht
    [DataRow(-1)] // negatief
    [DataRow(999999)] // bestaat niet
    public void GetVluchtInformatie_OngeldigeVlucht_Null(int vluchtId)
    {
        // Arrange
        InformatieLogic logic = new();

        // Act
        VluchtInformatieModel? informatie = logic.GetVluchtInformatie(vluchtId);

        // Assert
        Assert.IsNull(informatie);
    }

    [TestMethod]
    [DataRow(390, 390.00, 585.00)] // 6 uur 30
    [DataRow(810, 810.00, 1215.00)] // 13 uur 30
    [DataRow(65, 65.00, 97.50)] // 1 uur 5
    public void GetPrijzenPerKlasse_Vluchtduur_JuistePrijzen(int vluchtduur, double economy, double business)
    {
        // Arrange: economy 1,00 en business 1,50 per minuut (uit de database)
        InformatieLogic logic = new();
        VluchtInformatieModel informatie = new VluchtInformatieModel { Vluchtduur = vluchtduur };

        // Act
        Dictionary<string, double> prijzen = logic.GetPrijzenPerKlasse(informatie);

        // Assert
        Assert.AreEqual(economy, prijzen["Economy"], 0.01);
        Assert.AreEqual(business, prijzen["Business"], 0.01);
    }

    [TestMethod]
    public void GetPrijzenPerKlasse_Business_DuurderDanEconomy()
    {
        // Arrange
        InformatieLogic logic = new();
        VluchtInformatieModel informatie = new VluchtInformatieModel { Vluchtduur = 120 };

        // Act
        Dictionary<string, double> prijzen = logic.GetPrijzenPerKlasse(informatie);

        // Assert
        Assert.IsTrue(prijzen["Business"] > prijzen["Economy"]);
    }

    [TestMethod]
    public void GetPrijzenPerKlasse_GeenVlucht_LegeLijst()
    {
        // Arrange
        InformatieLogic logic = new();

        // Act
        Dictionary<string, double> prijzen = logic.GetPrijzenPerKlasse(null);

        // Assert
        Assert.AreEqual(0, prijzen.Count);
    }

    [TestMethod]
    public void GetExtraBagagePrijs_Altijd_Vijftig()
    {
        // Arrange
        InformatieLogic logic = new();

        // Act
        double prijs = logic.GetExtraBagagePrijs();

        // Assert
        Assert.AreEqual(50.00, prijs, 0.01);
    }
}
