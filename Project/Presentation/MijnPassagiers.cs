static class MijnPassagiers
{
    static private PassagierLogic passagierLogic = new PassagierLogic();

    // Laat de opgeslagen passagiers zien om aan te passen of te verwijderen
    public static string Start()
    {
        AccountModel? currentAccount = AccountsLogic.CurrentAccount;
        if (currentAccount == null)
            return "U moet ingelogd zijn.";

        List<PassagierModel> passagiers = passagierLogic.GetMijnPassagiers(currentAccount.Id);
        if (passagiers.Count == 0)
            return "U heeft nog geen opgeslagen passagiers.";

        PassagierModel? passagier = KeuzeMenu.KiesPassagier(passagiers);
        if (passagier == null)
            return "";

        return KiesActie(passagier, currentAccount.Id);
    }

    // Laat de gegevens zien en vraagt of de gebruiker wil aanpassen of verwijderen
    private static string KiesActie(PassagierModel passagier, int gebruikerId)
    {
        ToonGegevens(passagier);
        string keuze = Invoer.VraagTotGeldig(
            "Wilt u deze passagier aanpassen (A), verwijderen (V) of terug (T)?",
            invoer => invoer.ToLower() == "a" || invoer.ToLower() == "v" || invoer.ToLower() == "t",
            "Kies A, V of T.");

        if (keuze.ToLower() == "a")
            return PasAan(passagier, gebruikerId);
        if (keuze.ToLower() == "v")
            return Verwijder(passagier, gebruikerId);
        return "";
    }

    // Vraagt nieuwe gegevens, leeg laten houdt de huidige waarde
    private static string PasAan(PassagierModel passagier, int gebruikerId)
    {
        passagier.Naam = VraagNieuweWaarde("Voornaam", passagier.Naam, passagierLogic.IsValidNaam, "Voornaam mag alleen letters bevatten.");
        passagier.Achternaam = VraagNieuweWaarde("Achternaam", passagier.Achternaam, passagierLogic.IsValidAchternaam, "Achternaam mag alleen letters bevatten.");
        passagier.Email = VraagNieuweWaarde("E-mailadres", passagier.Email, passagierLogic.IsValidEmail, "Ongeldig e-mailadres, bijvoorbeeld naam@voorbeeld.nl.");
        passagier.PaspoortNummer = VraagNieuweWaarde("Paspoortnummer", passagier.PaspoortNummer, passagierLogic.IsValidPaspoortNummer, "Het paspoortnummer moet 5-20 letters of cijfers bevatten.");
        passagier.GeboorteDatum = VraagNieuweWaarde("Geboortedatum (dd-MM-yyyy)", passagier.GeboorteDatum, passagierLogic.IsValidGeboorteDatum, "Gebruik dd-MM-yyyy en een datum in het verleden.");
        passagier.Telefoonnummer = VraagNieuweWaarde("Telefoonnummer", passagier.Telefoonnummer, passagierLogic.IsValidTelefoonnummer, "Het telefoonnummer moet 7-15 cijfers bevatten.");
        passagier.PaspoortVerloopDatum = VraagNieuweWaarde("Paspoortverloopdatum (dd-MM-yyyy)", passagier.PaspoortVerloopDatum, passagierLogic.IsValidPaspoortVerloopDatum, "Gebruik dd-MM-yyyy en een datum in de toekomst.");

        if (passagierLogic.Update(passagier, gebruikerId))
            return "De passagier is aangepast.";
        return "De passagier kon niet worden aangepast.";
    }

    // Vraagt eerst om bevestiging en haalt de passagier dan van het account af
    private static string Verwijder(PassagierModel passagier, int gebruikerId)
    {
        Console.Write($"Weet u zeker dat u {passagier.Naam} {passagier.Achternaam} wilt verwijderen? (J/N): ");
        string keuze = Console.ReadLine() ?? "";
        if (keuze.Trim().ToLower() != "j")
            return "De passagier is niet verwijderd.";

        if (passagierLogic.Verwijder(passagier.ID, gebruikerId))
            return "De passagier is verwijderd.";
        return "De passagier kon niet worden verwijderd.";
    }

    // Vraagt een nieuwe waarde voor een veld, leeg laten geeft de huidige waarde terug
    private static string VraagNieuweWaarde(string veld, string huidig, Func<string, bool> controle, string foutmelding)
    {
        string invoer = Invoer.VraagTotGeldig(
            $"{veld} [{huidig}] (leeg laten = zo houden):",
            waarde => waarde == "" || controle(waarde),
            foutmelding);

        return invoer == "" ? huidig : invoer;
    }

    private static void ToonGegevens(PassagierModel passagier)
    {
        Menu.PrintTitel();
        Console.WriteLine($"Naam: {passagier.Naam} {passagier.Achternaam}");
        Console.WriteLine($"E-mailadres: {passagier.Email}");
        Console.WriteLine($"Paspoortnummer: {passagier.PaspoortNummer}");
        Console.WriteLine($"Geboortedatum: {passagier.GeboorteDatum}");
        Console.WriteLine($"Telefoonnummer: {passagier.Telefoonnummer}");
        Console.WriteLine($"Paspoortverloopdatum: {passagier.PaspoortVerloopDatum}");
        Console.WriteLine("");
    }
}
