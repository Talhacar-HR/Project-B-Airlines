using System.Globalization;

public class VluchtLogic
{
    private VluchtAccess _access = new();
    private VliegtuigLogic _vliegtuigLogic = new();
    private VliegveldLogic _vliegveldLogic = new();

    public VluchtLogic()
    {
    }

    public List<VluchtModel> GetAll()
    {
        return _access.GetAll();
    }

    public VluchtModel? GetById(int id)
    {
        return _access.GetById(id);
    }

    // Haalt het aantal geplande vluchten op dat bij een vliegveld hoort.
    public int AantalVluchtenBijVliegveld(int vliegveldId)
    {
        int aantal = _access.AantalVluchtenBijVliegveld(vliegveldId);
        return aantal;
    }

    // annuleeert alle vluchten die vertrekken of aankomen op een vliegveld
    public int AnnuleerVluchtenBijVliegveld(int vliegveldId)
    {
        int aantal = _access.AnnuleerVluchtenBijVliegveld(vliegveldId);
        return aantal;
    }

    public void Add(VluchtModel flight)
    {
        _access.Add(flight);
    }

    public bool Update(VluchtModel flight)
    {
        return _access.Update(flight);
    }

    public bool IsValidId(int id)
    {
        return _access.Exists(id);
    }

    public bool IsValidVliegtuigID(int vliegtuigID)
    {
        return _vliegtuigLogic.Exists(vliegtuigID);
    }

    public bool IsValidVertrekLocatie(int vertrekLocatie)
    {
        return _vliegveldLogic.Exists(vertrekLocatie);
    }

    public bool IsValidAankomstLocatie(int aankomstLocatie)
    {
        return _vliegveldLogic.Exists(aankomstLocatie);
    }

    public bool AreDifferentLocations(int vertrekLocatie, int aankomstLocatie)
    {
        return vertrekLocatie != aankomstLocatie;
    }

    public bool IsValidVertrekDatum(string vertrekDatum)
    {
        return DateOnly.TryParseExact(vertrekDatum, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }

    public bool IsValidVertrekTijd(string vertrekTijd)
    {
        return TimeOnly.TryParseExact(vertrekTijd, "HH:mm", out _);
    }

    public bool IsValidVertraging(string vertraging)
    {
        return TimeOnly.TryParseExact(vertraging, "HH:mm", out _);
    }

    public bool IsValidVluchtNummer(int vluchtNummer, int id)
    {
        return vluchtNummer > 0 && !_access.VluchtNummerExists(vluchtNummer, id);
    }
    
    public List<VluchtModel> Zoek(string zoekterm)
    {
        List<VluchtModel> gevonden = new List<VluchtModel>();

        if (string.IsNullOrWhiteSpace(zoekterm))
        {
            return gevonden;
        }

        string term = zoekterm.Trim();

        foreach (VluchtModel vlucht in GetAll())
        {
            if (vlucht.VluchtNummer.ToString() == term)
            {
                gevonden.Add(vlucht);
            }
        }

        return gevonden;
    }
}
