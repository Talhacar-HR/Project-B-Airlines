static class VliegtuigenMenu
{
    static private VliegtuigenLogic vliegtuigenLogic = new VliegtuigenLogic();
    static private VliegtuigLogic vliegtuigLogic = new VliegtuigLogic();
    static private VliegveldLogic vliegveldLogic = new VliegveldLogic();
    static private DrawTableLogic drawTableLogic = new DrawTableLogic();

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
        List<List<string>> data = [];
        data.Add(["Staartnummer", "Huidige Locatie", "Model", "Merk"]);

        foreach (VliegtuigenModel vliegtuig in vliegtuigenLogic.GetAll())
        {
            VliegtuigModel? model = vliegtuigLogic.GetById(vliegtuig.VliegtuigID);
            VliegveldModel? vliegveld = vliegveldLogic.GetById(vliegtuig.HuidigeLocatie);
            data.Add([$"{vliegtuig.Staartnummer}", $"{vliegveld?.Naam ?? "Onbekend"}", $"{model?.Model ?? "Onbekend"}", $"{model?.Merk ?? "Onbekend"}"]);
        }

        if (data.Count == 0)
            return "Geen vliegtuigen gevonden.";

        var table = drawTableLogic.DrawTable(data, "vliegtuig");
        return table.Header + "\n" + string.Join("\n", table.Rows);
    }
}