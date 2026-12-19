// Alle gegevens die het informatiescherm van een vlucht nodig heeft
public class VluchtInformatieModel
{
    public long VluchtNummer { get; set; }

    public string Vertrek { get; set; } = "";

    public string Aankomst { get; set; } = "";

    public string VertrekDatum { get; set; } = "";

    public string VertrekTijd { get; set; } = "";

    // Vluchtduur in minuten
    public int Vluchtduur { get; set; }

    public string VliegtuigModel { get; set; } = "";

    public string VliegtuigMerk { get; set; } = "";
}
