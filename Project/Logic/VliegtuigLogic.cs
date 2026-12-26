public class VliegtuigLogic
{
    private VliegtuigAccess _access = new();
    private VliegtuigenAccess _vliegtuigenAccess = new();
    private VluchtAccess _vluchtAccess = new();
    private VliegveldAccess _vliegveldAccess = new();
    private StoelAccess _stoelAccess = new();
    private ReserveringAccess _reserveringAccess = new();

    public VliegtuigLogic()
    {
    }

    public List<VliegtuigModel> GetAll()
    {
        return _access.GetAll();
    }

    public bool Exists(int id)
    {
        return _access.Exists(id);
    }

    public VliegtuigModel? GetById(int id)
    {
        return _access.GetById(id);
    }

    public VliegtuigOverzichtModel? GetVliegtuigOverzicht(string staartNummer)
    {
        string gezocht = staartNummer.Trim().ToUpper();
        if (gezocht == "")
        {
            return null;
        }

        VliegtuigenModel? vliegtuig = _vliegtuigenAccess.GetByStaartNummer(gezocht);
        if (vliegtuig == null)
        {
            return null;
        }

        VliegtuigModel? type = _access.GetById(vliegtuig.VliegtuigID);
        if (type == null)
        {
            return null;
        }

        int totaal = _stoelAccess.GetByVliegtuigId(type.ID).Count;
        VliegtuigOverzichtModel overzicht = new VliegtuigOverzichtModel(vliegtuig, type);

        foreach (VluchtModel vlucht in _vluchtAccess.GetByVliegtuigenId(vliegtuig.ID))
        {
            string van = GetVliegveldNaam(vlucht.VertrekLocatie);
            string naar = GetVliegveldNaam(vlucht.AankomstLocatie);
            int bezet = _reserveringAccess.GetBezetteStoelIds(vlucht.ID).Count;

            overzicht.Vluchten.Add(new VliegtuigVluchtModel(vlucht, van, naar, bezet, totaal));
        }

        return overzicht;
    }

    private string GetVliegveldNaam(int vliegveldId)
    {
        VliegveldModel? vliegveld = _vliegveldAccess.GetById(vliegveldId);
        if (vliegveld == null)
        {
            return "Onbekend";
        }

        return vliegveld.Naam;
    }
    // Verwijdert een vliegtuigmodel als het nog actief is.
    public bool Verwijder(int id)
    {
        // Controleert of het vliegtuigmodel bestaat en actief is.
        if (!_access.Exists(id))
            return false;

        // Zet het vliegtuigmodel op inactief.
        bool verwijderd = _access.Deactiveer(id);

        return verwijderd;
    }
}
