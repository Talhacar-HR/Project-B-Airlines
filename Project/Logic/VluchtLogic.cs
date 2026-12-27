using System.Globalization;

public class VluchtLogic
{
    private VluchtAccess _access = new();
    private VliegtuigLogic _vliegtuigLogic = new();
    private VliegveldLogic _vliegveldLogic = new();
    private VliegtuigenAccess _vliegtuigenAccess = new();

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
    // Voegt alleen een vlucht toe als het vliegtuigmodel actief is.
    public bool Add(VluchtModel flight)
    {
        if (!IsValidVliegtuigenID(flight.VliegtuigenID))
        return false;

        _access.Add(flight);
        return true;
    }

    public bool Update(VluchtModel flight)
    {
        return _access.Update(flight);
    }

    public bool IsValidId(int id)
    {
        return _access.Exists(id);
    }
    
    // Checkt of een toestel bestaat en het vliegtuigmodel actief is.
    public bool IsValidVliegtuigenID(int vliegtuigenID)
    {
        // Haalt het individuele vliegtuig op.
        VliegtuigenModel? vliegtuig = _vliegtuigenAccess.GetById(vliegtuigenID);

        // Controleert of het vliegtuig bestaat.
        if (vliegtuig == null)
            return false;

        // Controleert of het bijbehorende vliegtuigmodel actief is.
        return _vliegtuigLogic.Exists(vliegtuig.VliegtuigID);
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

    // Vluchtduur moet uu:mm zijn (bv. 06:30) en tussen 0:30 en 20:00 uur liggen
    public bool IsValidVluchtduur(string vluchtduur)
    {
        if (!TimeSpan.TryParseExact(vluchtduur, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan duur))
            return false;

        return duur >= TimeSpan.FromMinutes(30) && duur <= TimeSpan.FromHours(20);
    }

    // Zet een vluchtduur (uu:mm) om naar minuten, bv. 06:30 wordt 390. Ongeldig geeft 0.
    public int VluchtduurInMinuten(string vluchtduur)
    {
        if (!IsValidVluchtduur(vluchtduur))
            return 0;

        TimeSpan duur = TimeSpan.ParseExact(vluchtduur, @"hh\:mm", CultureInfo.InvariantCulture);
        return (int)duur.TotalMinutes;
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

   // Verwijdert een vlucht als deze nog actief is.
    public bool Verwijder(int id)
    {
        if (!_access.Exists(id))
        return false;

        bool verwijderd = _access.Deactiveer(id);

        return verwijderd;
    }
}
