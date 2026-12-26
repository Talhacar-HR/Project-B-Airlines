static class VliegtuigMenu
{
    static private VliegtuigLogic vliegtuigLogic = new VliegtuigLogic();
    static private VliegtuigenLogic vliegtuigenLogic = new VliegtuigenLogic();
    static private VliegveldLogic vliegveldLogic = new VliegveldLogic();

    public static void Start()
    {
        string feedback = "";
        string[] menuOptions = { "1 - Vliegtuig Modellen Overzicht", "2 - Vliegtuigen Overzicht", "3 - Toevoegen", "4 - Aanpassen","5 - Verwijderen", "0 - Terug" };

        bool menuRunning = true;
        while (menuRunning)
        {
            string menuInput = MenuOptions(feedback, menuOptions);

            if (menuInput == "1")
                feedback = Overzicht();
            else if (menuInput == "2")
                feedback = VliegtuigenMenu.Overzicht();
            else if (menuInput == "3")
                feedback = Toevoegen();
            else if (menuInput == "4")
                feedback = Aanpassen();
            else if (menuInput == "5")
                feedback = Verwijderen();
            else if (menuInput == "0")
                menuRunning = false;
            else
                feedback = "Ongeldige keuze.";
        }
    }

    public static string MenuOptions(string feedback, string[] menuOptions)
    {
        int selectedIndex = 0;

        while (true)
        {
            Menu.PrintTitel();

            if (feedback != "")
            {
                Console.WriteLine(feedback);
                Console.WriteLine("");
            }

            Console.WriteLine("Vliegtuigen beheren");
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
        // deze is voor jou Ahmet-Enes
        return "Deze functie is nog niet geimplementeerd.";
    }

    public static string Toevoegen()
    {
        string mijnKeuzes = "";

        Menu.PrintTitel(mijnKeuzes);
        VliegtuigModel? gekozenVliegtuig = KeuzeMenu.KiesVliegtuigModel();
        if (gekozenVliegtuig is null)
            return "Vlucht niet aangepast; er is geen vliegtuig gekozen.";
        mijnKeuzes += $"Gekozen model: {gekozenVliegtuig.Model}";

        Menu.PrintTitel(mijnKeuzes);
        string staartnummer = Invoer.VraagTotGeldig(
            "Staartnummer: ",
            input => !vliegtuigenLogic.CheckStaartnummer(input.ToUpper()),
            "Dit staartnummer bestaat al!"
        );
        mijnKeuzes += $"\nGekozen staartnummer: {staartnummer}";

        Menu.PrintTitel(mijnKeuzes);
        VliegveldModel? huidigeLocatie = KeuzeMenu.KiesVliegveld("vertrekvliegveld");
        if (huidigeLocatie is null)
            return "Geen vertrekvliegveld gekozen; vlucht niet toegevoegd.";
        mijnKeuzes += $"\nGekozen locatie: {huidigeLocatie.Naam}, {huidigeLocatie.Stad}";

        if (CheckPlane(gekozenVliegtuig.ID, staartnummer, huidigeLocatie.ID, 0, out VliegtuigenModel plane))
        {
            vliegtuigenLogic.Add(plane);
            return $"Vliegtuig toegevoegd.\n{mijnKeuzes}";
        }
        else
        {
            return "Vliegtuig niet toegevoegd; er ging iets fout.";
        }
    }

    public static string Aanpassen()
    {
        string mijnKeuzes = "";

        VliegtuigenModel? currentPlane = KeuzeMenu.KiesVliegtuig(aanpassen: true);
        if (currentPlane is null)
        {
            return "Geen vliegtuig gekozen; er zijn geen wijzigingen aangebracht.";
        }
        int id = currentPlane.ID;

        if (vliegtuigenLogic.IsInFlight(currentPlane))
            return "Dit vliegtuig heeft een toegewezen vlucht; aanpassen is momenteel niet mogelijk.";

        ToonVliegtuig(currentPlane, mijnKeuzes);
        VliegtuigModel? gekozenModel = KeuzeMenu.KiesVliegtuigModel(currentPlane.VliegtuigID, aanpassen: true);
        if (gekozenModel is null)
            return "Vliegtuig niet aangepast; er is geen model gekozen.";
        mijnKeuzes += $"  Gekozen model: {gekozenModel.Model} ({gekozenModel.Merk})\n";

        ToonVliegtuig(currentPlane, mijnKeuzes);
        string staartnummerInput = Invoer.VraagTotGeldig(
            $"Mogelijk nieuw staartnummer [{currentPlane.Staartnummer}]: ",
            input => string.IsNullOrWhiteSpace(input)
                || input.Trim().Equals(currentPlane.Staartnummer, StringComparison.OrdinalIgnoreCase)
                || !vliegtuigenLogic.CheckStaartnummer(input.Trim().ToUpperInvariant()),
            "Dit staartnummer bestaat al."
        );
        string staartnummer = string.IsNullOrWhiteSpace(staartnummerInput)
            ? currentPlane.Staartnummer
            : staartnummerInput.Trim().ToUpperInvariant();
        mijnKeuzes += $"  Gekozen staartnummer: {staartnummer}\n";

        ToonVliegtuig(currentPlane, mijnKeuzes);
        VliegveldModel? huidigeLocatie = KeuzeMenu.KiesVliegveld(
            "huidige locatie",
            currentPlane.HuidigeLocatie,
            aanpassen: true
        );
        if (huidigeLocatie is null)
            return "Vliegtuig niet aangepast; er is geen huidige locatie gekozen.";
        mijnKeuzes += $"  Gekozen huidige locatie: {huidigeLocatie.Naam}, {huidigeLocatie.Stad}";

        ToonVliegtuig(currentPlane, mijnKeuzes);
        Console.WriteLine("Wilt u deze aanpassingen bevestigen? (J/N)");
        if (Console.ReadLine()?.Trim().ToLowerInvariant() != "j")
            return "Vliegtuig niet aangepast; bevestiging geannuleerd.";

        if (CheckPlane(gekozenModel.ID, staartnummer, huidigeLocatie.ID, id, out VliegtuigenModel plane))
        {
            if (vliegtuigenLogic.Update(plane))
            {
                return $"Vliegtuig aangepast.\n{mijnKeuzes}";
            }
            else
            {
                return $"Er bestaat geen vliegtuig met ID {id}.";
            }
        }
        return "Vliegtuig niet aangepast; er ging iets fout.";
    }

    private static bool CheckPlane(int vliegtuigModelId, string staartnummer, int huidigeLocatie, int id, out VliegtuigenModel plane)
    {
        bool isValid = true;

        if (!vliegtuigLogic.Exists(vliegtuigModelId))
            isValid = false;

        if (vliegveldLogic.GetById(huidigeLocatie) is VliegveldModel gekozenVliegveld)
            huidigeLocatie = gekozenVliegveld.ID;
        else
            isValid = false;

        plane = new VliegtuigenModel(id, vliegtuigModelId, staartnummer, huidigeLocatie);
        return isValid;
    }

    private static void ToonVliegtuig(VliegtuigenModel vliegtuig, string mijnKeuzes)
    {
        VliegveldModel? vliegveld = vliegveldLogic.GetById(vliegtuig.HuidigeLocatie);
        VliegtuigModel? vliegtuigM = vliegtuigLogic.GetById(vliegtuig.VliegtuigID);

        Menu.PrintTitel();
        Console.WriteLine("Gekozen vliegtuig:");
        Console.WriteLine($"  Model:            {vliegtuigM?.Model ?? "Onbekend"}");
        Console.WriteLine($"  Staartnummer:     {vliegtuig.Staartnummer}");
        Console.WriteLine($"  Huidige locatie:  {vliegveld?.Naam ?? "Onbekend"}, {vliegveld?.Stad ?? "Onbekend"}");
        Console.WriteLine("");
        if (mijnKeuzes != "")
        {
            Console.WriteLine("Gekozen wijzigingen:");
            Console.WriteLine(mijnKeuzes);
        }
    }

    public static void ToonVerwijderWaarschuwing(VliegtuigModel vliegtuig)
    {
        // Maakt het scherm leeg en toont de titel.
    Menu.PrintTitel();

    // Toont het gekozen vliegtuigmodel.
    Console.WriteLine($"Gekozen model: {vliegtuig.Model}");
    Console.WriteLine($"Merk: {vliegtuig.Merk}");

    // Waarschuwt de beheerder voor de gevolgen.
    Console.WriteLine("");
    Console.WriteLine("Let op: dit vliegtuigmodel wordt verwijderd.");
    Console.WriteLine("Het model kan niet meer gebruikt worden voor nieuwe vluchten.");
    Console.WriteLine("Bestaande vluchten blijven behouden.");
    }

    private static bool BevestigVerwijderen()
    {
        // Vraagt om bevestiging.
        Console.Write("Weet u zeker dat u dit vliegtuigmodel wilt verwijderen? (J/N): ");

        // Leest de keuze van de gebruiker.
        string? keuze = Console.ReadLine();

        // Controleert of de gebruiker J heeft ingevoerd.
        if (keuze?.Trim().ToLower() == "j") // trim vw spaties aan begin en eind van de input
            return true;

        // Bij N of andere invoer wordt niets verwijderd.
        return false;
    }

    public static string Verwijderen()
    {
        // Laat de beheerder een vliegtuigmodel kiezen.
        VliegtuigModel? vliegtuig = KeuzeMenu.KiesVliegtuigModel();

        // Stopt als er geen vliegtuigmodel is gekozen.
        if (vliegtuig == null)
            return "Geen vliegtuigmodel gekozen.";

        // Toont de waarschuwing.
        ToonVerwijderWaarschuwing(vliegtuig);

        // Stopt als de beheerder niet bevestigt.
        if (!BevestigVerwijderen())
            return "Vliegtuigmodel niet verwijderd.";

        // Roept de Logic-layer aan om het model te verwijderen.
        bool verwijderd = vliegtuigLogic.Verwijder(vliegtuig.ID);

        // Controleert of het verwijderen is gelukt.
        if (verwijderd)
            return "Vliegtuigmodel succesvol verwijderd.";

        return "Vliegtuigmodel kon niet worden verwijderd.";
    }
}
