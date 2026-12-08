public class VliegveldModel
{
    public int ID { get; set; }

    public string Naam { get; set; }

    public string Stad { get; set; }

    public string Land { get; set; }

    public string Afkorting { get; set; }

    public bool Actief { get; set; } = true;

    public VliegveldModel()
    {
    }

    public VliegveldModel(int id, string naam, string stad, string land, string afkorting, bool actief = true)
    {
        ID = id;
        Naam = naam;
        Stad = stad;
        Land = land;
        Afkorting = afkorting;
        Actief = actief;
    }
}