namespace UnitTests;

[TestClass]
public sealed class VluchtPrijsTests
{
    [TestMethod]
    [DataRow(390, 1.00, 390.00)] // economy, 6 uur 30
    [DataRow(390, 1.50, 585.00)] // business, 6 uur 30
    [DataRow(65, 1.50, 97.50)] // business, 1 uur 5
    [DataRow(0, 1.00, 0.00)] // geen vluchtduur
    [DataRow(100, -1.00, 0.00)] // negatieve prijs
    public void BerekenVluchtPrijs_MinutenEnPrijs_JuisteVluchtprijs(int minuten, double prijsPerMinuut, double verwacht)
    {
        // Arrange
        PrijsLogic logic = new();

        // Act
        double prijs = logic.BerekenVluchtPrijs(minuten, prijsPerMinuut);

        // Assert
        Assert.AreEqual(verwacht, prijs, 0.01);
    }

    [TestMethod]
    public void BerekenVluchtPrijs_LangereVlucht_IsDuurder()
    {
        // Arrange
        PrijsLogic logic = new();

        // Act
        double kort = logic.BerekenVluchtPrijs(60, 1.00);
        double lang = logic.BerekenVluchtPrijs(600, 1.00);

        // Assert
        Assert.IsTrue(lang > kort);
    }

    [TestMethod]
    public void BerekenVanafPrijs_Vlucht_PrijsVanGoedkoopsteKlasse()
    {
        // Arrange: economy kost 1,00 per minuut (uit de database)
        PrijsLogic logic = new();
        VluchtModel vlucht = new VluchtModel { Vluchtduur = 390 };

        // Act
        double prijs = logic.BerekenVanafPrijs(vlucht);

        // Assert
        Assert.AreEqual(390.00, prijs, 0.01);
    }

    [TestMethod]
    public void BerekenVanafPrijs_GeenVlucht_Nul()
    {
        // Arrange
        PrijsLogic logic = new();

        // Act
        double prijs = logic.BerekenVanafPrijs(null!);

        // Assert
        Assert.AreEqual(0, prijs);
    }
}
