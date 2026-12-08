public class VliegveldLogic
{
    private VliegveldAccess _access = new();

    public VliegveldLogic()
    {
    }

    public List<VliegveldModel> GetAll()
    {
        return _access.GetAll();
    }

    public bool Exists(int id)
    {
        return _access.Exists(id);
    }

    public VliegveldModel? GetById(int id)
    {
        return _access.GetById(id);
    }

    public void Add(VliegveldModel airport)
    {
        _access.Add(airport);
    }

    public bool Update(VliegveldModel airport)
    {
        return _access.Update(airport);
    }

    public bool IsValidNaam(string naam)
    {
        return !string.IsNullOrWhiteSpace(naam);
    }

    public bool IsValidStad(string stad)
    {
        return !string.IsNullOrWhiteSpace(stad);
    }

    public bool IsValidLand(string land)
    {
        return !string.IsNullOrWhiteSpace(land);
    }

    public bool IsValidAfkorting(string afkorting)
    {
        return !string.IsNullOrWhiteSpace(afkorting);
    }

    public List<VliegveldModel> Zoek(string zoekterm)
    {
        List<VliegveldModel> gevonden = new List<VliegveldModel>();

        if (string.IsNullOrWhiteSpace(zoekterm))
        {
            Console.WriteLine("Dit gaat fout 1", gevonden, " - ", zoekterm);
            return gevonden;
        }

        string term = zoekterm.Trim().ToLower();

        foreach (VliegveldModel vliegveld in _access.GetAll())
        {
            if (vliegveld.Afkorting.ToLower() == term)
            {
                gevonden.Add(vliegveld);
            }
        }

        return gevonden;
    }
    public int AantalVluchten(int vliegveldId)
    {
        VluchtLogic vluchtLogic = new VluchtLogic(); // maakt object

        int aantal = vluchtLogic.AantalVluchtenBijVliegveld(vliegveldId); // haalt aantal vluchten op die bij dat vliegtuig horen

        return aantal; // geeft aantal vluchten terug.
    }

    private void AnnuleerReserveringen(int vliegtuigId)
    {
        ReserveringLogic reserveringLogic = new ReserveringLogic(); // object aanmaken
        reserveringLogic.AnnuleerReserveringenBijVliegveld(vliegtuigId); 
        // annuleert vluchten, door de mthode in  reserveringslogic layer en die weer in acces
    }

    private void AnnuleerVluchten(int vliegveldId)
    {
        // Maakt een object aan van VluchtLogic.
        VluchtLogic vluchtLogic = new VluchtLogic();
        vluchtLogic.AnnuleerVluchtenBijVliegveld(vliegveldId); // VliegveldLogic → VluchtLogic → VluchtAccess → database.
        // Roept VluchtLogic aan om de gekoppelde vluchten te annuleren.
    }

    private bool DeactiveerVliegveld(int vliegveldId) // VliegveldLogic --> VliegveldAccess -->  SQLite-database.
    {
        // Roept VliegveldAccess aan om Actief op 0 te zetten.
        bool gelukt = _access.Deactiveer(vliegveldId);

        // Geeft true terug als het vliegveld is veranderd, anders false.
        return gelukt;
    }

    public bool Verwijder(int vliegveldId)
    {
        bool verwijderd;

        if (!_access.Exists(vliegveldId))
            return false;

        AnnuleerReserveringen(vliegveldId); // annuleert alle gekoopelde reserveringen
        AnnuleerVluchten(vliegveldId); // annuleert alle gekoopelde vluchten
        verwijderd = DeactiveerVliegveld(vliegveldId); // zet het vliegveld opinactief

        return verwijderd;// geeft terug of verwijderen is gelukt
    }
}
