static class VliegtuigenMenu
{
    static private VliegtuigenLogic VliegtuigenLogic = new VliegtuigenLogic();
    static private VliegtuigLogic VliegtuigLogic = new VliegtuigLogic();
    static private VliegveldLogic vliegveldLogic = new VliegveldLogic();
    /*
    ### Als beheerder wil ik vliegtuigen herkennen en aanpassen aan de hand van hun staartnummer, zodat ik weet om welk vliegtuig het gaat.
    Elk vliegtuig heeft een uniek staartnummer.
    Het vliegtuigoverzicht toont model, merk en staartnummer, netjes uitgelijnd.
    Bij aanpassen wordt gevraagd naar het model en het staartnummer.
    Een vliegtuig dat in een geplande vlucht zit, kan niet aangepast worden.
    De bug bij het aanpassen van een vliegtuig is opgelost.
    */
    public static string Overzicht()
    {
        List<List<string>> vliegtuigenFormat = [];
        string vliegtuigen = "";

        vliegtuigenFormat.Add(["Staartnummer", "Huidige Locatie", "Model", "Merk"]);

        foreach (VliegtuigenModel vliegtuig in VliegtuigenLogic.ShowAll())
        {
            VliegtuigModel? model = VliegtuigLogic.GetById(vliegtuig.VliegtuigID);
            VliegveldModel? vliegveld = vliegveldLogic.GetById(vliegtuig.HuidigeLocatie);
            vliegtuigenFormat.Add([$"{vliegtuig.Staartnummer}", $"{vliegveld?.Naam ?? "Onbekend"}", $"{model?.Model ?? "Onbekend"}", $"{model?.Merk ?? "Onbekend"}"]);
        }

        if (vliegtuigenFormat.Count == 1)
            return "Geen vliegtuigen gevonden.";

        int modelWidth = vliegtuigenFormat.Max(vliegtuig => vliegtuig[0].Length);
        int merkWidth = vliegtuigenFormat.Max(vliegtuig => vliegtuig[1].Length);
        int staartnummerWidth = vliegtuigenFormat.Max(vliegtuig => vliegtuig[2].Length);
        int locatieWidth = vliegtuigenFormat.Max(vliegtuig => vliegtuig[3].Length);

        foreach (List<string> vliegtuigList in vliegtuigenFormat.Take(1))
        {
            string model = vliegtuigList[0].PadRight(modelWidth);
            string merk = vliegtuigList[1].PadRight(merkWidth);
            string staartnummer = vliegtuigList[2].PadRight(staartnummerWidth);
            string locatie = vliegtuigList[3].PadRight(locatieWidth);

            vliegtuigen += $"\n{model} | {merk} | {staartnummer} | {locatie}";
        }

        vliegtuigen += $"\n{new string('-', modelWidth)}-+-{new string('-', merkWidth)}-+-{new string('-', staartnummerWidth)}-+-{new string('-', locatieWidth)}";

        foreach (List<string> vliegtuigList in vliegtuigenFormat.Skip(1))
        {
            string model = vliegtuigList[0].PadRight(modelWidth);
            string merk = vliegtuigList[1].PadRight(merkWidth);
            string staartnummer = vliegtuigList[2].PadRight(staartnummerWidth);
            string locatie = vliegtuigList[3].PadRight(locatieWidth);

            vliegtuigen += $"\n{model} | {merk} | {staartnummer} | {locatie}";
        }
        return vliegtuigen;
    }
}