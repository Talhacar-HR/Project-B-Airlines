static class VliegveldMenu
{
    static private VliegveldLogic vliegveldLogic = new VliegveldLogic();
    static private DrawTableLogic drawTableLogic = new DrawTableLogic();

    public static void Start()
    {
        string feedback = "";

        bool menuRunning = true;
        while (menuRunning)
        {
            string menuInput = MenuOptions(feedback);

            if (menuInput == "1")
                feedback = Overzicht();
            else if (menuInput == "2")
                feedback = Toevoegen();
            else if (menuInput == "3")
                feedback = Aanpassen();
            else if (menuInput == "4")
                feedback = Verwijderen();
            else if (menuInput == "0")
                menuRunning = false;
            else
                Console.WriteLine("Ongeldige keuze.");
        }
    }

    public static string MenuOptions(string feedback)
    {
        string[] menuOptions = { "1 - Overzicht", "2 - Toevoegen", "3 - Aanpassen", 
        "4 - Verwijderen","0 - Terug" };
        int selectedIndex = 0;

        while (true)
        {
            Menu.PrintTitel();

            if (feedback != "")
            {
                Console.WriteLine(feedback);
                Console.WriteLine("");
            }

            Console.WriteLine("Vliegvelden beheren");
            for (int i = 0; i < menuOptions.Length; i++)
            {
                string marker = i == selectedIndex ? "> " : "  ";
                Console.WriteLine($"{marker}{menuOptions[i]}");
            }

            ConsoleKey key = Console.ReadKey(intercept: true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    selectedIndex = Math.Max(0, selectedIndex - 1);
                    break;
                case ConsoleKey.DownArrow:
                    selectedIndex = Math.Min(menuOptions.Length - 1, selectedIndex + 1);
                    break;
                case ConsoleKey.Enter:
                    return menuOptions[selectedIndex][0].ToString();
                case ConsoleKey.Escape:
                    return "0";
            }
        }
    }

    public static string Overzicht()
    {
        List<VliegveldModel> airports = vliegveldLogic.GetAll();
        if (airports.Count == 0)
            return "Geen vliegvelden gevonden";

        List<List<string>> airportData = [];
        airportData.Add(["Naam", "Stad", "Land", "Afkorting", "Actief"]);
        foreach (VliegveldModel airport in airports)
            airportData.Add([airport.Naam, airport.Stad, airport.Land, airport.Afkorting, airport.Actief.ToString()]);

        var table = drawTableLogic.DrawTable(airportData, "vliegveld");
        return table.Header + "\n" + string.Join("\n", table.Rows);
    }

    public static string Toevoegen()
    {
        string mijnKeuzes = "";
        string naam = Invoer.VraagTotGeldig(
            "Vliegveld naam: ",
            vliegveldLogic.IsValidNaam,
            "Naam is verplicht.");
        mijnKeuzes += $"Gekozen naam: {naam}\n";
        string stad = Invoer.VraagTotGeldig(
            "Stad: ",
            vliegveldLogic.IsValidStad,
            "Stad is verplicht.");
        mijnKeuzes += $"Gekozen stad: {stad}\n";
        string land = Invoer.VraagTotGeldig(
            "Land: ",
            vliegveldLogic.IsValidLand,
            "Land is verplicht.");
        mijnKeuzes += $"Gekozen land: {land}\n";
        string afkorting = Invoer.VraagTotGeldig(
            "Afkorting: ",
            vliegveldLogic.IsValidAfkorting,
            "Afkorting is verplicht.");
        mijnKeuzes += $"Gekozen afkorting: {afkorting}\n";

        if (CheckAirport(0, naam, stad, land, afkorting, out VliegveldModel airport))
        {
            vliegveldLogic.Add(airport);
            return $"Vliegveld toegevoegd.\n{mijnKeuzes}";
        }
        return "Vliegveld niet toegevoegd; er ging iets fout.";
    }

    public static string Aanpassen()
    {
        string mijnKeuzes = "";

        VliegveldModel? currentAirport = KeuzeMenu.KiesVliegveld("vliegveld", aanpassen: true);
        if (currentAirport is null)
        {
            return "Geen vliegveld gekozen; er is niets aangepast.";
        }
        int id = currentAirport.ID;

        ToonVliegveld(currentAirport, mijnKeuzes);
        string naam = Invoer.VraagTotGeldig(
            $"Mogelijk nieuwe naam [{currentAirport.Naam}]: ",
            input => string.IsNullOrWhiteSpace(input) || vliegveldLogic.IsValidNaam(input),
            "Naam is verplicht.");
        if (string.IsNullOrWhiteSpace(naam)) naam = currentAirport.Naam;
        mijnKeuzes += $"Gekozen naam: {naam}\n";

        ToonVliegveld(currentAirport, mijnKeuzes);
        string stad = Invoer.VraagTotGeldig(
            $"Mogelijk nieuwe stad [{currentAirport.Stad}]: ",
            input => string.IsNullOrWhiteSpace(input) || vliegveldLogic.IsValidStad(input),
            "Stad is verplicht.");
        if (string.IsNullOrWhiteSpace(stad)) stad = currentAirport.Stad;
        mijnKeuzes += $"Gekozen stad: {stad}\n";

        ToonVliegveld(currentAirport, mijnKeuzes);
        string land = Invoer.VraagTotGeldig(
            $"Mogelijk nieuw land [{currentAirport.Land}]: ",
            input => string.IsNullOrWhiteSpace(input) || vliegveldLogic.IsValidLand(input),
            "Land is verplicht.");
        if (string.IsNullOrWhiteSpace(land)) land = currentAirport.Land;
        mijnKeuzes += $"Gekozen land: {land}\n";

        ToonVliegveld(currentAirport, mijnKeuzes);
        string afkorting = Invoer.VraagTotGeldig(
            $"Mogelijk nieuwe afkorting [{currentAirport.Afkorting}]: ",
            input => string.IsNullOrWhiteSpace(input) || vliegveldLogic.IsValidAfkorting(input),
            "Afkorting is verplicht.");
        if (string.IsNullOrWhiteSpace(afkorting)) afkorting = currentAirport.Afkorting;
        mijnKeuzes += $"Gekozen afkorting: {afkorting}\n";

        ToonVliegveld(currentAirport, mijnKeuzes);

        Console.WriteLine("Wilt u deze aanpassingen bevestigen? (J/N)");
        if (Console.ReadLine()?.ToLower() == "n")
        {
            return "Vliegveld niet aangepast; bevestiging geannuleerd.";
        }

        if (!CheckAirport(id, naam, stad, land, afkorting, out VliegveldModel airport))
            return "Vliegveld niet aangepast; er is iets foutgegaan tijdens het checken.";

        if (vliegveldLogic.Update(airport))
        {
            return $"Vliegveld aangepast.\n{mijnKeuzes}";
        }
        else
        {
            return $"Er bestaat geen vliegveld {id}.";
        }
    }
    private static bool CheckAirport(int id, string naam, string stad, string land, string afkorting, out VliegveldModel airport)
    {
        bool isValid = true;

        if (!vliegveldLogic.IsValidNaam(naam))
        {
            Console.WriteLine("Naam is verplicht.");
            isValid = false;
        }

        if (!vliegveldLogic.IsValidStad(stad))
        {
            Console.WriteLine("Stad is verplicht.");
            isValid = false;
        }

        if (!vliegveldLogic.IsValidLand(land))
        {
            Console.WriteLine("Land is verplicht.");
            isValid = false;
        }

        if (!vliegveldLogic.IsValidAfkorting(afkorting))
        {
            Console.WriteLine("Afkorting is verplicht.");
            isValid = false;
        }

        airport = new VliegveldModel(id, naam, stad, land, afkorting);
        return isValid;
    }

    private static void ToonVliegveld(VliegveldModel vliegveld, string mijnKeuzes)
    {
        Menu.PrintTitel();
        Console.WriteLine("Gevonden/gekozen vliegveld:");
        Console.WriteLine($"  Naam:      {vliegveld.Naam}");
        Console.WriteLine($"  Stad:      {vliegveld.Stad}");
        Console.WriteLine($"  Land:      {vliegveld.Land}");
        Console.WriteLine($"  Afkorting: {vliegveld.Afkorting}");
        Console.WriteLine("");
        if (mijnKeuzes != "")
        {
            Console.WriteLine(mijnKeuzes);
        }
        Console.WriteLine("Laat de overige velden leeg om ze ongewijzigd te laten.");
    }

    // Toont een waarschuwing als het vliegveld nog geplande vluchten heeft.
    private static void ToonVerwijderWaarschuwing(VliegveldModel vliegveld, int aantal)
    {
        // Maakt het scherm leeg en laat de titel zien.
        Menu.PrintTitel();

        // laat het het gekozen vliegveld zien.
        Console.WriteLine($"Gekozen vliegveld: {vliegveld.Naam}");

        // Checkt of er nog geplande vluchten zijn.
        if (aantal > 0)
        {
            Console.WriteLine($"Let op: er zijn {aantal} geplande vluchten gekoppeld.");
            Console.WriteLine("Deze vluchten en bijbehorende reserveringen worden geannuleerd.");
        }
    }

    // Vraagt of de beheerder het vliegveld wil verwijderen.
    private static bool BevestigVerwijderen()
    {
        // Vraagt om bevestiging.
        Console.Write("Weet u zeker dat u dit vliegveld wilt verwijderen? (J/N): ");

        // Leest de keuze van de gebruiker.
        string? keuze = Console.ReadLine();

        // Controleert of de gebruiker J heeft ingevoerd.
        if (keuze?.Trim().ToLower() == "j")
        {
            return true;
        }

        // Bij N of andere invoer wordt niet verwijderd.
        return false;
    }

    // Regelt het verwijderen van een vliegveld.
    public static string 
    Verwijderen()
    {
        // Laat de beheerder een vliegveld kiezen.
        VliegveldModel? vliegveld = KeuzeMenu.KiesVliegveld("vliegveld", aanpassen: true);

        // Stopt als er geen vliegveld is gekozen.
        if (vliegveld == null)
            return "Geen vliegveld gekozen.";

        // Haalt het aantal gekoppelde geplande vluchten op.
        int aantal = vliegveldLogic.AantalVluchten(vliegveld.ID);

        // laat het gekozen vliegveld en waarschuwingen zien.
        ToonVerwijderWaarschuwing(vliegveld, aantal);
        // Stopt als de beheerder niet bevestigt.
        if (!BevestigVerwijderen())
            return "Vliegveld niet verwijderd.";

        // Roept de Logic-layer aan om het vliegveld te verwijderen.
        bool verwijderd = vliegveldLogic.Verwijder(vliegveld.ID);
        // Controleert of het verwijderen is gelukt.
        if (verwijderd)
            return "Vliegveld succesvol verwijderd.";

        return "Vliegveld kon niet worden verwijderd.";
    }
}
