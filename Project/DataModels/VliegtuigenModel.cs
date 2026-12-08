public class VliegtuigenModel
{
    public int ID { get; set; }

    public int VliegtuigID { get; set; }

    public string Staartnummer { get; set; }

    public int HuidigeLocatie { get; set; }

    public VliegtuigenModel()
    {
    }

    public VliegtuigenModel(int id, int vliegtuigID, string staartnummer, int huidigeLocatie)
    {
        ID = id;
        VliegtuigID = vliegtuigID;
        Staartnummer = staartnummer;
        HuidigeLocatie = huidigeLocatie;
    }
}