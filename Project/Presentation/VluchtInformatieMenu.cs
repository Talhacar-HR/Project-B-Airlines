static class VluchtInformatieMenu
{
    static private InformatieLogic informatieLogic = new InformatieLogic();

    // Menu na het kiezen van een vlucht: reserveren, informatie bekijken of terug
    public static string Start(FlightModel vlucht, string mijnKeuzes)
    {
        while (true)
        {
            string? keuze = KeuzeMenu.KiesOptie(
                $"{mijnKeuzes}\n\nWat wilt u doen met deze vlucht?",
                new List<string> { "Reserveren", "Informatie", "Terug" });

            if (keuze == "Reserveren")
                return VluchtBoeken.Start(vlucht.ID, vlucht.FlightNumber, mijnKeuzes);

            if (keuze != "Informatie")
                return "Er is geen vlucht gereserveerd.";

            if (ToonInformatie(vlucht.ID))
                return VluchtBoeken.Start(vlucht.ID, vlucht.FlightNumber, mijnKeuzes);
        }
    }

    // Laat de informatie zien. Geeft true als de gebruiker wil reserveren.
    private static bool ToonInformatie(int vluchtId)
    {
        VluchtInformatieModel? informatie = informatieLogic.GetVluchtInformatie(vluchtId);
        if (informatie == null)
            return false;

        string? keuze = KeuzeMenu.KiesOptie(
            MaakInformatieTekst(informatie),
            new List<string> { "Doorgaan met reserveren", "Terug naar het menu" });

        return keuze == "Doorgaan met reserveren";
    }

    // De hele informatietekst: vlucht, kosten en regels
    private static string MaakInformatieTekst(VluchtInformatieModel informatie)
    {
        return MaakVluchtTekst(informatie) + "\n" + MaakKostenTekst(informatie) + "\n" + MaakRegelsTekst();
    }

    // De details van de vlucht
    private static string MaakVluchtTekst(VluchtInformatieModel informatie)
    {
        return "Vluchtinformatie\n" +
            $"Vluchtnummer: {informatie.VluchtNummer}\n" +
            $"Van: {informatie.Vertrek}\n" +
            $"Naar: {informatie.Aankomst}\n" +
            $"Vertrek: {informatie.VertrekDatum} om {informatie.VertrekTijd}\n" +
            $"Vluchtduur: {informatie.Vluchtduur / 60:00}:{informatie.Vluchtduur % 60:00} uur\n" +
            $"Vliegtuig: {informatie.VliegtuigModel}\n";
    }

    // De prijs per klasse en de prijs van extra bagage
    private static string MaakKostenTekst(VluchtInformatieModel informatie)
    {
        string tekst = "Kosten (per passagier)\n";
        foreach (KeyValuePair<string, double> prijs in informatieLogic.GetPrijzenPerKlasse(informatie))
        {
            tekst += $"- {prijs.Key}: {PrijsLogic.FormatBedrag(prijs.Value)}\n";
        }
        tekst += "- De prijs hangt af van de vluchtduur en de gekozen stoelklasse.\n";
        tekst += $"- Extra bagage: {PrijsLogic.FormatBedrag(informatieLogic.GetExtraBagagePrijs())} per passagier.\n";
        return tekst;
    }

    // Basisregels over bagage en wijzigingen
    private static string MaakRegelsTekst()
    {
        return "Bagage\n" +
            "- Extra bagage kiest u per passagier tijdens het boeken.\n\n" +
            "Wijzigingen van boekingen\n" +
            "- Een bevestigde boeking kan nog niet in de app gewijzigd of geannuleerd worden.\n" +
            "- Opgeslagen passagiers kunt u aanpassen via 'Mijn passagiers'.\n";
    }
}
