public class VluchtModel
{
    public int ID { get; set; }

    public int VliegtuigenID { get; set; }

    public int VertrekLocatie { get; set; }

    public int AankomstLocatie { get; set; }

    public string VertrekDatum { get; set; }

    public string VertrekTijd { get; set; }

    public string Vertraging { get; set; }

    public int VluchtNummer { get; set; }

    public double Prijs { get; set; }

    // Vluchtduur in minuten (bv. 390 = 6 uur en 30 minuten)
    public int Vluchtduur { get; set; }

    public string Status { get; set; } = "Gepland";

    public VluchtModel()
    {
    }

    // Oude constructor behouden zodat VluchtMenu.cs blijft werken
    public VluchtModel(int id, int vliegtuigenID, int vertrekLocatie, int aankomstLocatie,
        string vertrekDatum, string vertrekTijd, string vertraging, int vluchtNummer)
    {
        ID = id;
        VliegtuigenID = vliegtuigenID;
        VertrekLocatie = vertrekLocatie;
        AankomstLocatie = aankomstLocatie;
        VertrekDatum = vertrekDatum;
        VertrekTijd = vertrekTijd;
        Vertraging = vertraging;
        VluchtNummer = vluchtNummer;
        Prijs = 0;
    }

    // Nieuwe constructor incl prijs
    public VluchtModel(int id, int vliegtuigenID, int vertrekLocatie, int aankomstLocatie,
        string vertrekDatum, string vertrekTijd, string vertraging, int vluchtNummer, double prijs)
    {
        ID = id;
        VliegtuigenID = vliegtuigenID;
        VertrekLocatie = vertrekLocatie;
        AankomstLocatie = aankomstLocatie;
        VertrekDatum = vertrekDatum;
        VertrekTijd = vertrekTijd;
        Vertraging = vertraging;
        VluchtNummer = vluchtNummer;
        Prijs = prijs;
    }
}