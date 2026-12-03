static class StoelMenu
{
    static private StoelLogic stoelLogic = new StoelLogic();

    public static string Overzicht()
    {
        List<StoelModel> seats = stoelLogic.GetAll();
        if (seats.Count == 0)
            return "Geen stoelen gevonden.";

        int longest = seats.SelectMany(seat => new[]
                            {
                                seat.ID.ToString(),
                                seat.VliegtuigID.ToString(),
                                seat.StoelNummer,
                                seat.RijNummer,
                                seat.StoelKlasse.ToString()
                            })
                            .Max(value => value.Length);

        string stoelen = "";
        foreach (StoelModel seat in seats)
            stoelen += $"ID: {seat.ID}, Vliegtuig-ID: {seat.VliegtuigID}, Stoelnummer: {seat.StoelNummer}, Rijnummer: {seat.RijNummer}, Stoelklasse: {seat.StoelKlasse}\n";
        stoelen += $"Longest characters: {longest}";
        return stoelen;
    }
}