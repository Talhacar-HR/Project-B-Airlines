namespace UnitTests;

[TestClass]
public sealed class VluchtduurTests
{
    [TestMethod]
    [DataRow("06:30", true)] // goed
    [DataRow("00:30", true)] // minimum
    [DataRow("20:00", true)] // maximum
    [DataRow("00:10", false)] // te kort
    [DataRow("20:30", false)] // te lang
    [DataRow("25:00", false)] // bestaat niet
    [DataRow("6:30", false)] // geen 2 cijfers
    [DataRow("abc", false)] // geen tijd
    [DataRow("", false)] // leeg
    public void IsValidVluchtduur_Invoer_JuisteUitkomst(string vluchtduur, bool verwacht)
    {
        // Arrange
        VluchtLogic logic = new();

        // Act
        bool uitkomst = logic.IsValidVluchtduur(vluchtduur);

        // Assert
        Assert.AreEqual(verwacht, uitkomst);
    }

    [TestMethod]
    [DataRow("06:30", 390)] // 6 uur en 30 minuten
    [DataRow("01:05", 65)] // 1 uur en 5 minuten
    [DataRow("00:30", 30)] // alleen minuten
    [DataRow("abc", 0)] // ongeldig
    public void VluchtduurInMinuten_Invoer_JuisteMinuten(string vluchtduur, int verwacht)
    {
        // Arrange
        VluchtLogic logic = new();

        // Act
        int minuten = logic.VluchtduurInMinuten(vluchtduur);

        // Assert
        Assert.AreEqual(verwacht, minuten);
    }
}
