public class PrijsLogic
{
    // Vaste prijs voor extra bagage per passagier
    public const double ExtraBagagePrijs = 50;

    private ReserveringLogic _reserveringLogic = new();
    private VluchtLogic _vluchtLogic = new();
    private StoelLogic _stoelLogic = new();
    private StoelKlasseLogic _stoelKlasseLogic = new();

    public PrijsLogic()
    {
    }

    // Prijs voor 1 passagier: vluchtprijs + stoeltoeslag + eventueel extra bagage
    public double BerekenPrijsPerPassagier(double vluchtPrijs, double stoelToeslag, bool extraBagage)
    {
        double prijs = vluchtPrijs + stoelToeslag;

        // Bagagekosten tellen alleen mee als extra bagage gekozen is
        if (extraBagage)
        {
            prijs += ExtraBagagePrijs;
        }

        return prijs;
    }

    // Vluchtprijs = vluchtduur in minuten x prijs per minuut van de stoelklasse
    public double BerekenVluchtPrijs(int minuten, double prijsPerMinuut)
    {
        if (minuten <= 0 || prijsPerMinuut < 0)
            return 0;

        return Math.Round(minuten * prijsPerMinuut, 2);
    }

    // "Vanaf"-prijs van een vlucht: met de goedkoopste stoelklasse (Economy)
    public double BerekenVanafPrijs(VluchtModel vlucht)
    {
        if (vlucht == null)
            return 0;

        return BerekenVluchtPrijs(vlucht.Vluchtduur, GetLaagstePrijsPerMinuut());
    }

    // Laagste prijs per minuut van alle stoelklassen (uit de database)
    private double GetLaagstePrijsPerMinuut()
    {
        List<StoelKlasseModel> klassen = _stoelKlasseLogic.GetAll();
        if (klassen.Count == 0)
            return 0;

        return klassen.Min(klasse => klasse.PrijsPerMinuut);
    }

    // Prijsregels voor het prijsoverzicht: 1 regel per passagier.
    // Werkt ook voor stoelen die nog niet zijn opgeslagen (voor het bevestigen).
    public List<PrijsRegelModel> GetPrijsRegels(int vluchtId, List<ReserveringsStoelModel> stoelen)
    {
        List<PrijsRegelModel> regels = new List<PrijsRegelModel>();

        VluchtModel? vlucht = _vluchtLogic.GetById(vluchtId);
        if (vlucht == null || stoelen == null)
        {
            return regels;
        }

        foreach (ReserveringsStoelModel stoel in stoelen)
        {
            regels.Add(MaakPrijsRegel(vlucht, stoel));
        }

        return regels;
    }

    // Totaalprijs van een vlucht met gekozen stoelen: alle prijsregels bij elkaar
    public double BerekenTotaalprijs(int vluchtId, List<ReserveringsStoelModel> stoelen)
    {
        double totaal = 0;
        foreach (PrijsRegelModel regel in GetPrijsRegels(vluchtId, stoelen))
        {
            totaal += regel.Prijs;
        }

        // Afronden op centen, zodat er geen getallen als 859.9800000001 uitkomen
        return Math.Round(totaal, 2);
    }

    // Geeft een bedrag terug als "€ 1.234,56" (Nederlandse notatie)
    public static string FormatBedrag(double bedrag)
    {
        return "€ " + bedrag.ToString("N2", new System.Globalization.CultureInfo("nl-NL"));
    }

    // Tekst voor na het bevestigen: boekingscode, per passagier stoel/bagage/prijs en het totaal
    public string MaakBevestigingsTekst(int vluchtId, List<ReserveringsStoelModel> stoelen, int boekingsCode)
    {
        string tekst = "\nUw reservering is bevestigd!";
        tekst += $"\nUw boekingscode is: {boekingsCode}\n";

        int nummer = 1;
        foreach (PrijsRegelModel regel in GetPrijsRegels(vluchtId, stoelen))
        {
            string bagage = regel.ExtraBagage ? "ja" : "nee";
            tekst += $"\nPassagier {nummer}: stoel {regel.StoelNummer}, extra bagage: {bagage}, {FormatBedrag(regel.Prijs)}";
            nummer++;
        }

        tekst += "\n--------------------------------------------";
        tekst += $"\nTotaalprijs: {FormatBedrag(BerekenTotaalprijs(vluchtId, stoelen))}";
        return tekst;
    }

    // Totaalprijs van een opgeslagen reservering.
    // Een onbekende reservering of een reservering zonder passagiers geeft 0 terug (geen crash).
    public double BerekenTotaalprijs(int reserveringId)
    {
        ReserveringModel? reservering = _reserveringLogic.GetById(reserveringId);
        if (reservering == null)
        {
            return 0;
        }

        List<ReserveringsStoelModel> stoelen = _reserveringLogic.GetStoelenByReserveringId(reserveringId);
        return BerekenTotaalprijs(reservering.VluchtID, stoelen);
    }

    // Maakt 1 prijsregel voor 1 passagier
    private PrijsRegelModel MaakPrijsRegel(VluchtModel vlucht, ReserveringsStoelModel reserveringsStoel)
    {
        StoelModel? stoel = _stoelLogic.GetById(reserveringsStoel.StoelID);
        string stoelNummer = stoel == null ? "" : stoel.StoelNummer;

        // Vanaf-prijs (Economy) + het verschil met de gekozen stoelklasse
        double vanafPrijs = BerekenVanafPrijs(vlucht);
        double klassePrijs = BerekenVluchtPrijs(vlucht.Vluchtduur, GetPrijsPerMinuut(reserveringsStoel.StoelID));
        double toeslag = Math.Round(klassePrijs - vanafPrijs, 2);

        bool extraBagage = reserveringsStoel.ExtraBagage == 1;
        double prijs = BerekenPrijsPerPassagier(vanafPrijs, toeslag, extraBagage);

        return new PrijsRegelModel(vlucht.VluchtNummer, vanafPrijs, stoelNummer, toeslag, extraBagage, prijs);
    }

    // Zoekt de prijs per minuut van de stoelklasse van een stoel op.
    // Bestaat de stoel of stoelklasse niet, dan geldt de laagste prijs (Economy).
    private double GetPrijsPerMinuut(int stoelId)
    {
        StoelModel? stoel = _stoelLogic.GetById(stoelId);
        if (stoel == null)
        {
            return GetLaagstePrijsPerMinuut();
        }

        StoelKlasseModel? stoelKlasse = _stoelKlasseLogic.GetById(stoel.StoelKlasse);
        if (stoelKlasse == null)
        {
            return GetLaagstePrijsPerMinuut();
        }

        return stoelKlasse.PrijsPerMinuut;
    }
}
