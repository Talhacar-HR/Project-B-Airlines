public class InformatieLogic
{
    private InformatieAccess _access = new();

    // Geeft de details van een vlucht. Geen geldige vlucht geeft null.
    public VluchtInformatieModel? GetVluchtInformatie(int vluchtId)
    {
        if (vluchtId <= 0)
            return null;

        return _access.GetVluchtInformatie(vluchtId);
    }

    // Prijs van deze vlucht per stoelklasse, bv. Economy 810 en Business 1215
    public Dictionary<string, double> GetPrijzenPerKlasse(VluchtInformatieModel? informatie)
    {
        Dictionary<string, double> prijzen = new Dictionary<string, double>();
        if (informatie == null)
            return prijzen;

        StoelKlasseLogic stoelKlasseLogic = new StoelKlasseLogic();
        PrijsLogic prijsLogic = new PrijsLogic();
        foreach (StoelKlasseModel klasse in stoelKlasseLogic.GetAll())
        {
            prijzen[klasse.Naam] = prijsLogic.BerekenVluchtPrijs(informatie.Vluchtduur, klasse.PrijsPerMinuut);
        }

        return prijzen;
    }

    // Wat extra bagage kost per passagier
    public double GetExtraBagagePrijs()
    {
        return PrijsLogic.ExtraBagagePrijs;
    }
}
