static class VliegtuigBekijkenMenu
{
    static private VliegtuigLogic vliegtuigLogic = new VliegtuigLogic();

    public static void Start()
    {
        string staartNummer = VraagStaartNummer();
        if (staartNummer == "")
        {
            return;
        }

        VliegtuigOverzichtModel? overzicht = vliegtuigLogic.GetVliegtuigOverzicht(staartNummer);
        if (overzicht == null)
        {
            Console.WriteLine($"Er is geen vliegtuig met staartnummer {staartNummer.Trim().ToUpper()}.");
            WachtOpToets();
            return;
        }

        int keuze = 0;
        int aantalKeuzes = overzicht.Vluchten.Count + 2;

        while (true)
        {
            ToonOverzicht(overzicht, keuze);

            ConsoleKey toets = Console.ReadKey(true).Key;

            if (toets == ConsoleKey.UpArrow && keuze > 0)
            {
                keuze -= 1;
            }
            else if (toets == ConsoleKey.DownArrow && keuze < aantalKeuzes - 1)
            {
                keuze += 1;
            }
            else if (toets == ConsoleKey.Escape)
            {
                return;
            }
            else if (toets == ConsoleKey.Enter)
            {
                if (keuze == 0)
                {
                    StoelkaartMenu.Bekijk(overzicht.Vliegtuig.ID, 0, $"Vliegtuig {overzicht.Vliegtuig.Staartnummer} (zonder vlucht)");
                }
                else if (keuze == aantalKeuzes - 1)
                {
                    return;
                }
                else
                {
                    VliegtuigVluchtModel vlucht = overzicht.Vluchten[keuze - 1];
                    string titel = $"Vlucht {vlucht.Vlucht.VluchtNummer}: {vlucht.Van} -> {vlucht.Naar}   Bezet: {vlucht.Bezet}/{vlucht.Totaal}   Vrij: {vlucht.Vrij}";
                    StoelkaartMenu.Bekijk(overzicht.Vliegtuig.ID, vlucht.Vlucht.ID, titel);
                }
            }
        }
    }

    private static string VraagStaartNummer()
    {
        Menu.PrintTitel();
        Console.WriteLine("Vliegtuig bekijken");
        Console.WriteLine("Typ een staartnummer, of druk op Enter om een vliegtuig uit de lijst te kiezen:");
        string invoer = Console.ReadLine() ?? "";

        if (invoer.Trim() != "")
        {
            return invoer;
        }

        VliegtuigenModel? gekozen = KeuzeMenu.KiesVliegtuig();
        if (gekozen == null)
        {
            return "";
        }

        return gekozen.Staartnummer;
    }

    private static void ToonOverzicht(VliegtuigOverzichtModel overzicht, int keuze)
    {
        Console.Clear();
        Menu.PrintTitel();
        Console.WriteLine($"Vliegtuig {overzicht.Vliegtuig.Staartnummer} - {overzicht.Type.Model}");
        Console.WriteLine("Pijltjes omhoog/omlaag = kiezen   Enter = bekijken   Esc = terug");
        Console.WriteLine("");

        ToonKeuze("Plattegrond bekijken (zonder vlucht)", keuze == 0);
        Console.WriteLine("");

        if (overzicht.Vluchten.Count == 0)
        {
            Console.WriteLine("Dit vliegtuig is nog niet ingepland.");
        }
        else
        {
            ToonVluchtenTabel(overzicht, keuze);
        }

        Console.WriteLine("");
        ToonKeuze("Terug", keuze == overzicht.Vluchten.Count + 1);
    }

    private static void ToonVluchtenTabel(VliegtuigOverzichtModel overzicht, int keuze)
    {
        List<List<string>> rijen = new List<List<string>>();
        rijen.Add(new List<string> { "Vluchtnummer", "Van", "Naar", "Vertrektijd", "Bezet/Totaal" });

        foreach (VliegtuigVluchtModel vlucht in overzicht.Vluchten)
        {
            rijen.Add(new List<string>
            {
                vlucht.Vlucht.VluchtNummer.ToString(),
                vlucht.Van,
                vlucht.Naar,
                vlucht.Vlucht.VertrekDatum + " " + vlucht.Vlucht.VertrekTijd,
                vlucht.Bezet + "/" + vlucht.Totaal
            });
        }

        List<int> breedtes = new List<int>();
        for (int kolom = 0; kolom < rijen[0].Count; kolom += 1)
        {
            int breedte = 0;
            foreach (List<string> rij in rijen)
            {
                if (rij[kolom].Length > breedte)
                {
                    breedte = rij[kolom].Length;
                }
            }
            breedtes.Add(breedte);
        }

        for (int i = 0; i < rijen.Count; i += 1)
        {
            string regel = "";
            for (int kolom = 0; kolom < rijen[i].Count; kolom += 1)
            {
                if (kolom > 0)
                {
                    regel += " | ";
                }
                regel += rijen[i][kolom] + new string(' ', breedtes[kolom] - rijen[i][kolom].Length);
            }

            if (i == 0)
            {
                Console.WriteLine("  " + regel);
                Console.WriteLine("  " + new string('-', regel.Length));
            }
            else
            {
                ToonKeuze(regel, keuze == i);
            }
        }
    }

    private static void ToonKeuze(string tekst, bool geselecteerd)
    {
        if (geselecteerd)
        {
            Console.WriteLine("> " + tekst);
        }
        else
        {
            Console.WriteLine("  " + tekst);
        }
    }

    private static void WachtOpToets()
    {
        Console.WriteLine("Druk op een toets om terug te gaan.");
        Console.ReadKey(true);
    }
}
